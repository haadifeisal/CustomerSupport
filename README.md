CustomerSupport API är ett containeriserat .NET-projekt som distribueras i Azure med Kubernetes. Fokus ligger på modern molninfrastruktur, säker hantering av hemligheter och automatiserad byggning av applikationen.

Terraform används för Infrastructure as Code. Azure-resurserna definieras i kod, vilket gör miljön reproducerbar och versionshanterad. Terraform skapar bland annat Resource Group, AKS-kluster, Azure Container Registry, Azure Key Vault, identiteter och rolltilldelningar.

Azure Kubernetes Service, AKS, kör API:t och PostgreSQL som containrar. API:t körs i en Deployment och PostgreSQL i en StatefulSet med beständig lagring. Kubernetes Services hanterar intern kommunikation: API:t når databasen via  customer-support-db-svc  och API:t exponeras genom  customer-support-api-svc .

Azure Container Registry, ACR, lagrar Docker-imagen för CustomerSupport API. GitHub Actions bygger, testar och pushar automatiskt imagen till ACR när kod pushas till huvudgrenen. AKS får  AcrPull -behörighet så att klustret kan hämta API-imagen från det privata containerregistret.

Azure Key Vault används för att lagra databasens användarnamn och lösenord. Secrets ligger inte i Git, Helm-filer eller GitHub Actions. Detta minskar risken att känslig information exponeras.

För att AKS ska kunna läsa secrets från Key Vault används Azure Workload Identity. Terraform skapar en User Assigned Managed Identity och ger den rollen  Key Vault Secrets User . En Kubernetes ServiceAccount kopplas till denna Azure-identitet. När API- och PostgreSQL-poddarna använder ServiceAccounten kan de få kortlivade Azure-tokens och läsa secrets utan client secrets eller lösenord.

Secrets Store CSI Driver och en SecretProviderClass hämtar  customer-support-db-username  och  customer-support-db-password  från Key Vault. De synkroniseras till Kubernetes Secrets, som sedan används av API:t och PostgreSQL som miljövariabler.

Helm används för att paketera och distribuera Kubernetes-resurserna. Helm-manifesten innehåller Deployment, StatefulSet, Services, ServiceAccount och SecretProviderClass. Detta gör det enklare att installera eller uppdatera lösningen i AKS.

Projektet visar en komplett cloud-native process: Terraform skapar Azure-infrastrukturen, GitHub Actions bygger och pushar Docker-imagen till ACR, Helm distribuerar lösningen till AKS och Workload Identity hämtar säkert databashemligheter från Key Vault.
