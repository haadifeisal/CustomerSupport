output "resource_group_name" {
  value = azurerm_resource_group.rg1.name
}

output "client_id" {
  description = "The application id of AzureAD application created."
  value       = module.serviceprincipal.client_id
}

output "client_secret" {
  description = "Password for service principal."
  value       = module.serviceprincipal.client_secret
  sensitive   = true

}

output "acr_login_server" {
  description = "The login server for the Azure Container Registry."
  value       = module.aks.acr_login_server
}

output "key_vault_workload_identity_client_id" {
  description = "Client ID for the Kubernetes Key Vault workload identity."
  value       = azurerm_user_assigned_identity.key_vault_workload.client_id
}