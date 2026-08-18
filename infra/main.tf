resource "azurerm_resource_group" "rg1" {
  name     = var.rgname
  location = var.location
}

module "serviceprincipal" {
  source                 = "./modules/serviceprincipal"
  service_principal_name = var.service_principal_name

  depends_on = [
    azurerm_resource_group.rg1
  ]
}

resource "azurerm_role_assignment" "rolespn" {
  scope                = "/subscriptions/${var.SUB_ID}"
  role_definition_name = "Contributor"
  principal_id         = module.serviceprincipal.service_principal_object_id

  depends_on = [
    module.serviceprincipal
  ]
}

module "keyvault" {
  source                      = "./modules/keyvault/serviceprincipal"
  keyvault_name               = var.keyvault_name
  location                    = var.location
  resource_group_name         = var.rgname
  service_principal_name      = var.service_principal_name
  service_principal_object_id = module.serviceprincipal.service_principal_object_id
  service_principal_tenant_id = module.serviceprincipal.service_principal_tenant_id

  depends_on = [
    module.serviceprincipal
  ]
}

resource "azurerm_key_vault_secret" "service_principal_client_secret" {
  name         = var.key_vault_secret_name
  value        = module.serviceprincipal.client_secret
  key_vault_id = module.keyvault.keyvault_id

  depends_on = [
    module.keyvault
  ]
}

#create Azure Kubernetes Service
module "aks" {
  source                 = "./modules/aks/"
  service_principal_name = var.service_principal_name
  client_id              = module.serviceprincipal.client_id
  client_secret          = module.serviceprincipal.client_secret
  cluster_name           = var.aks_cluster_name
  acr_name               = var.acr_name
  location               = var.location
  resource_group_name    = var.rgname

  depends_on = [
    module.serviceprincipal
  ]

}

resource "azurerm_role_assignment" "aks_acr_pull" {
  scope                = module.aks.acr_id
  role_definition_name = "AcrPull"
  principal_id         = module.serviceprincipal.service_principal_object_id

  depends_on = [
    module.aks
  ]
}

resource "azurerm_user_assigned_identity" "key_vault_workload" {
  name                = "id-customersupport-kv-dev-euw"
  location            = var.location
  resource_group_name = var.rgname
}

resource "azurerm_federated_identity_credential" "key_vault_workload" {
  name                = "customer-support-keyvault"
  resource_group_name = var.rgname
  parent_id           = azurerm_user_assigned_identity.key_vault_workload.id
  audience            = ["api://AzureADTokenExchange"]
  issuer              = module.aks.oidc_issuer_url
  subject             = "system:serviceaccount:customer-support:customer-support-keyvault"
}

resource "azurerm_role_assignment" "key_vault_workload_secrets_user" {
  scope                = module.keyvault.keyvault_id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_user_assigned_identity.key_vault_workload.principal_id
}

resource "local_file" "kubeconfig" {
  depends_on = [module.aks]
  filename   = "./kubeconfig"
  content    = module.aks.config

}