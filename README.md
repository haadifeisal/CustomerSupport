CustomerSupport API är ett molnbaserat system för hantering av kundsupportärenden. Syftet är att erbjuda ett REST API där användare eller andra system kan skapa, läsa, uppdatera och ta bort supportärenden. Varje ärende innehåller bland annat titel, beskrivning, status, prioritet, skapare och skapad tidpunkt.

Projektet är byggt med .NET 9 och ASP.NET Core Web API. ASP.NET Core används för att skapa REST-baserade endpoints som kan anropas från exempelvis ett webbgränssnitt, en mobilapplikation eller andra tjänster. API:t är strukturerat med flera lager för att göra koden tydlig, testbar och lättare att underhålla.

Arkitekturen följer flödet:

Controller → Service → Repository → PostgreSQL

Controllers tar emot HTTP-anrop och returnerar svar till klienten. Service-lagret innehåller affärslogiken, medan Repository-lagret ansvarar för kommunikation med databasen. Projektet använder även Dependency Injection, vilket innebär att beroenden registreras centralt och automatiskt skickas till de klasser som behöver dem.

Data lagras i PostgreSQL, en relationsdatabas som passar bra för strukturerad information som supportärenden. Projektet använder Entity Framework Core som ORM, vilket kopplar C#-modeller till databastabeller och minskar behovet av att skriva SQL manuellt. Entity Framework Core-migrationer används för att skapa och uppdatera databasschemat på ett kontrollerat sätt.

Applikationen körs i Docker-containrar. Docker gör att API:t kan köras på samma sätt lokalt, i en testmiljö och i Azure. API:t byggs till en Docker-image med .NET SDK i ett byggsteg och körs sedan i en mindre ASP.NET-runtime-container.

Docker-imagen lagras i Azure Container Registry (ACR). ACR är ett privat containerregister i Azure där den färdiga API-imagen sparas innan den distribueras till Kubernetes. GitHub Actions använder ACR-autentisering för att pusha nya versioner av API-imagen till registret.

Azure-infrastrukturen definieras med Terraform. Terraform är ett Infrastructure as Code-verktyg, vilket innebär att Azure-resurser skapas och konfigureras med kod i stället för manuellt i Azure-portalen. Terraform skapar bland annat:

• Azure Resource Group
• Azure Kubernetes Service-kluster, AKS
• Azure Container Registry, ACR
• Azure Key Vault
• Microsoft Entra ID-applikation och Service Principal
• Rolltilldelningar för ACR och Key Vault
• User Assigned Managed Identity för säker åtkomst till Key Vault

Applikationen och PostgreSQL körs i Azure Kubernetes Service (AKS). AKS är Azure:s hanterade Kubernetes-tjänst och ansvarar för att köra, övervaka och starta om containrar. API:t körs i en Kubernetes Deployment och PostgreSQL körs i en StatefulSet, eftersom databasen behöver beständig lagring. PostgreSQL använder en Persistent Volume Claim för att datan ska finnas kvar även om databaspodden startas om.

Helm används för att distribuera Kubernetes-resurser. Helm samlar YAML-manifest för API:t, PostgreSQL, Services, ServiceAccount och Key Vault-integrationen. Kubernetes Services används för nätverk inom klustret. API:t kommunicerar med PostgreSQL genom den interna tjänsten  customer-support-db-svc , medan API:t exponeras internt genom  customer-support-api-svc .

Databasens användarnamn och lösenord lagras inte i källkoden eller i Helm-manifesten. I stället lagras de i Azure Key Vault som secrets. AKS hämtar dessa secrets genom Azure Workload Identity och Secrets Store CSI Driver.

En Kubernetes ServiceAccount identifierar API- och PostgreSQL-poddarna i AKS. ServiceAccounten är kopplad till en Azure User Assigned Managed Identity genom Workload Identity. Azure utfärdar då kortlivade tokens till poddarna, vilket gör att de kan läsa secrets från Key Vault utan att ett Azure-lösenord behöver lagras i Kubernetes eller GitHub.

En SecretProviderClass beskriver vilka Key Vault-secrets som ska hämtas. I detta projekt hämtas:

•  customer-support-db-username 
•  customer-support-db-password 

Dessa synkroniseras till Kubernetes Secrets och används som miljövariabler av både PostgreSQL och API:t. Detta är säkrare än att skriva lösenord direkt i YAML-filer, Terraform-filer eller GitHub Actions.

GitHub Actions används för CI/CD. När kod pushas till huvudgrenen körs automatiskt följande process:

1. .NET-projektet byggs.
2. Tester körs.
3. En Docker-image byggs.
4. Docker-imagen pushas till Azure Container Registry.
5. Den nya imagen kan sedan distribueras till AKS med Helm.

Projektet innehåller därför inte bara ett vanligt CRUD API. Det omfattar hela kedjan från backendutveckling och databasdesign till containerisering, testning, molninfrastruktur, Kubernetes, säker identitetshantering, secrets-hantering och CI/CD.

Det gör CustomerSupport API till ett större och mer verklighetsnära projekt, eftersom samma typer av verktyg och arkitektur används i moderna molnbaserade system.
