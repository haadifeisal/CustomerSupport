# Customer Support Helm chart

The chart deploys the Customer Support API and a single PostgreSQL instance. The API receives its database host, database, username, password, and SSL mode through environment variables. It connects to PostgreSQL through the chart's internal Kubernetes Service.

The chart reads the PostgreSQL username and password from Azure Key Vault and syncs them into Kubernetes Secrets. Ensure both `customer-support-db-username` and `customer-support-db-password` exist in `kv-cs-dev-euw` before installation.

## Deploy

After Terraform has created AKS and ACR, authenticate kubectl to the cluster:

```powershell
az aks get-credentials --resource-group rg-customersupport-dev-euw --name aks-customersupport-dev-euw --overwrite-existing
```

Create the application namespace:

```powershell
kubectl create namespace customer-support
```

Install or update the release:

```powershell
helm upgrade --install customer-support .\deploy\helm\customer-support --namespace customer-support
```

Check the rollout and access the API from your computer:

```powershell
kubectl rollout status deployment/customer-support-api -n customer-support
kubectl port-forward service/customer-support-api-svc 8080:80 -n customer-support
```

Browse to `http://localhost:8080/swagger`.

The Basic ACR is private. Terraform assigns the AKS service principal the `AcrPull` role scoped to the registry, so the API pod can pull its image without an `imagePullSecret`.
