variable "rgname" {
  type        = string
  description = "Resource group name following the rg-application-environment-region convention."
  default     = "rg-customersupport-dev-euw"
}

variable "location" {
  type    = string
  default = "westeurope"
}

variable "service_principal_name" {
  type        = string
  description = "Service principal display name."
  default     = "sp-customersupport-dev-euw"
}

variable "keyvault_name" {
  type        = string
  description = "Key Vault name. Add a unique suffix if this name is already taken globally."
  default     = "kv-cs-dev-euw"
}

variable "key_vault_secret_name" {
  type        = string
  description = "Name of the Key Vault secret that stores the service principal client secret."
  default     = "sp-customersupport-dev-euw-client-secret"
}

variable "aks_cluster_name" {
  type        = string
  description = "AKS cluster name."
  default     = "aks-customersupport-dev-euw"
}

variable "acr_name" {
  type = string
  description = "ACR name."
  default     = "acrcustomersupportdeveuw001"
}

variable "SUB_ID" {
  type = string
}