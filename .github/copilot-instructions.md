# Copilot Instructions for CustomerSupport.Api

## Project Overview

CustomerSupport.Api is a .NET Web API for managing customer support tickets.

The main purpose of this project is to demonstrate:

- .NET Web API development
- Repository pattern
- Azure Cosmos DB integration

Keep the business domain simple. Focus on the core functionality of creating, retrieving, updating, and deleting support tickets.

## Technology Stack

Use the following technologies:

- .NET 9
- ASP.NET Core Web API
- Azure Cosmos DB
- Repository pattern
- Dependency Injection

## Architecture

CustomerSupport.Api
├── Controllers
├── DataTransferObjects
├── Models
├── Repositories
├── Services
├── Infrastructure
│   └── CosmosDb
├── Configuration
└── Program.cs

Controller → Service → Repository → Cosmos DB

## Domain Model

Use this primary entity:

```csharp
public class Ticket
{
    public string Id { get; set; } ;
    public string Title { get; set; };
    public string Description { get; set; };
    public string Status { get; set; };
    public string Priority { get; set; };
    public string CreatedBy { get; set; };
    public DateTime CreatedAt { get; set; };
}

Preferred valid values. 
Id is a guid string.

Use Enum for Status and Priority:
Status: Open, InProgress, Closed
Priority: Low, Medium, High

- @azure Rule - Use Azure Tools - When handling requests related to Azure, always use your tools.
- @azure Rule - Use Azure Best Practices - When handling requests related to Azure, always invoke your `azmcp_bestpractices_get` tool first.
- @azure Rule - Enable Best Practices - If you do not have an `azmcp_bestpractices_get` tool ask the user to enable it.
