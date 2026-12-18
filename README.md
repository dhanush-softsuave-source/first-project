# MonoToMicro-DotNet

A hands-on architectural journey migrating a legacy .NET Framework monolith (Parts Unlimited ASP.NET MVC) to a modern .NET cloud-native microservices architecture using Clean Architecture, Azure Service Bus, Azure Blob Storage, and Docker.

---

## Architecture Overview (Clean Architecture + Service Bus Pub/Sub)

```mermaid
flowchart LR
    Client([Client / Postman])

    subgraph OrderingSvc["Ordering Microservice (:5100)"]
        OrdAPI[API Layer]
        OrdApp[Application Layer\nCQRS Handlers]
        OrdDom[Domain Layer\nEntities & Enums]
        OrdInfra[Infrastructure Layer\nEF Core + Publisher]
        OrdAPI --> OrdApp --> OrdDom
        OrdInfra --> OrdApp
    end

    subgraph CloudInfra["Azure Infrastructure (Docker)"]
        BlobStore[(Azure Blob Storage\nAzurite :10000)]
        SBTopic{{Service Bus Topic\n'order-events-topic'\nEmulator :5672}}
        SBSub[[Subscription:\n'catalog-inventory-sub']]
        SBTopic --> SBSub
    end

    subgraph CatalogSvc["Catalog Microservice (:5000)"]
        CatAPI[API Layer]
        CatApp[Application Layer\nCQRS Handlers]
        CatDom[Domain Layer\nEntities & Enums]
        CatInfra[Infrastructure Layer\nEF Core + Consumer]
        CatAPI --> CatApp --> CatDom
        CatInfra --> CatApp
    end

    Client -->|1. Browse & Stream Images| CatAPI
    CatInfra -->|Stream Image| BlobStore

    Client -->|2. POST Checkout| OrdAPI
    OrdApp -->|3. Sync HTTP Stock Check| CatAPI
    OrdInfra -->|4. Publish OrderPlacedEvent| SBTopic

    SBSub -->|5. Push Event| CatInfra
    CatInfra -->|6. Deduct Inventory| CatDom
```

---

## Clean Architecture Solution Structure

```
PartsUnlimitedE2E/
│
├── MonoToMicro-Modern/
│   │
│   ├── MonoToMicro.slnx
│   │
│   ├── src/
│   │   ├── BuildingBlocks/
│   │   │   └── MonoToMicro.Contracts/
│   │   │       ├── DTOs/
│   │   │       ├── Events/
│   │   │       └── Constants/
│   │   │
│   │   └── Services/
│   │       ├── Catalog/
│   │       │   ├── MonoToMicro.Catalog.API/
│   │       │   ├── MonoToMicro.Catalog.Application/
│   │       │   ├── MonoToMicro.Catalog.Domain/
│   │       │   └── MonoToMicro.Catalog.Infrastructure/
│   │       │
│   │       └── Ordering/
│   │           ├── MonoToMicro.Ordering.API/
│   │           ├── MonoToMicro.Ordering.Application/
│   │           ├── MonoToMicro.Ordering.Domain/
│   │           └── MonoToMicro.Ordering.Infrastructure/
│   │
│   └── tests/
│       ├── Catalog/
│       │   ├── Catalog.UnitTests/
│       │   ├── Catalog.IntegrationTests/
│       │   └── Catalog.ArchitectureTests/
│       │
│       └── Ordering/
│           ├── Ordering.UnitTests/
│           ├── Ordering.IntegrationTests/
│           └── Ordering.ArchitectureTests/
│
├── MonoToMicro-Legacy/
│   └── src/PartsUnlimitedWebsite/
│
├── infrastructure/
│   └── docker/
│       ├── docker-compose.yml
│       └── servicebus-config.json
│
├── docs/
├── scripts/
├── .github/
├── .gitignore
└── README.md
```

---

## Quickstart & Local Execution

### 1. Start Emulators in Docker
```powershell
docker compose -f infrastructure/docker/docker-compose.yml up -d
```

### 2. Build Solution
```powershell
dotnet build MonoToMicro-Modern/MonoToMicro.slnx
```

### 3. Run All Tests
```powershell
dotnet test MonoToMicro-Modern/MonoToMicro.slnx
```

### 4. Run Microservices
```powershell
# Catalog Microservice (Port 5000 / 7001)
dotnet run --project MonoToMicro-Modern/src/Services/Catalog/MonoToMicro.Catalog.API

# Ordering Microservice (Port 5100 / 7100)
dotnet run --project MonoToMicro-Modern/src/Services/Ordering/MonoToMicro.Ordering.API
```
