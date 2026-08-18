# Azure Infrastructure Architecture

```mermaid
flowchart TB
    subgraph Azure["Azure subscription"]
        subgraph RG["Resource group: rg-customersupport-dev-euw"]
            AKS["Azure Kubernetes Service<br/>var.aks_cluster_name"]
            KV["Azure Key Vault<br/>var.keyvault_name"]
            ACR["Azure Container Registry<br/>var.acr_name"]
        end

        AAD_APP["Microsoft Entra ID application<br/>sp-customersupport-dev-euw"]
        SP["Service principal"]
        PASSWORD["Service principal password"]
        ROLE["Role assignments<br/>Contributor: subscription<br/>AcrPull: registry"]
        SECRET["Key Vault secret<br/>sp-customersupport-dev-euw-client-secret"]
    end

    Terraform["Terraform"]
    Helm["Helm"]
    SSH["Local SSH public key<br/>~/.ssh/id_rsa.pub"]
    KUBECONFIG["Local kubeconfig file<br/>./kubeconfig"]

    Terraform --> RG
    Terraform --> AAD_APP
    Terraform --> ACR
    AAD_APP --> SP
    SP --> PASSWORD
    SP --> ROLE
    ROLE --> ACR
    PASSWORD --> SECRET
    SECRET --> KV
    PASSWORD -->|"AKS service principal credentials"| AKS
    SSH -->|"Linux admin access"| AKS
    Helm -->|"deploys API and PostgreSQL"| AKS
    ACR -->|"API image pull"| AKS
    AKS -->|"kube_config_raw"| KUBECONFIG
```

The service principal password is stored in Key Vault and also supplied directly to AKS by the current Terraform configuration. AKS does not currently retrieve that secret from Key Vault. Helm deploys the API image from ACR and the PostgreSQL StatefulSet into AKS.
