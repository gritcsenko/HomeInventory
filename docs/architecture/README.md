# Architecture

HomeInventory is a modular monolith: one deployable API that is composed of modules. The code is split into layers, and a feature such as user management has its own projects in each layer.

All projects are in [src/HomeInventory](../../src/HomeInventory). This document omits the `HomeInventory.` prefix of project names.

## Layers

| Layer | Projects | Responsibility |
| :--- | :--- | :--- |
| Host | `Api` | Starts the application and lists its modules |
| Presentation | `Web`, `Web.Framework`, `Web.UserManagement` | HTTP endpoints, authentication, authorization, error responses, health checks, OpenAPI |
| Contracts | `Contracts`, `Contracts.UserManagement`, `Contracts.Validations`, `Contracts.UserManagement.Validators` | Requests and responses of the API and their validators |
| Application | `Application`, `Application.Framework`, `Application.UserManagement`, `Application.UserManagement.Interfaces` | Use cases, commands and queries |
| Domain | `Domain`, `Domain.Primitives`, `Domain.UserManagement` | Aggregates, entities, value objects, domain events and repository interfaces |
| Infrastructure | `Infrastructure`, `Infrastructure.Framework`, `Infrastructure.UserManagement` | Database, repositories, outbox and password hashing |
| Modules SDK | `Modules`, `Modules.Interfaces` | Module contract and the host that loads modules |
| Core | `Core` | Types without domain knowledge, such as `Optional`, `Result` and `DirectedAcyclicGraph` |

## Project dependencies

An arrow points from a project to a project that it references. The diagram omits the test projects and the references that also follow from a longer path.

```mermaid
graph TD
    Api["Api"]
    Application["Application"]
    ApplicationFramework["Application.Framework"]
    ApplicationUserManagement["Application.UserManagement"]
    ApplicationUserManagementInterfaces["Application.UserManagement.Interfaces"]
    Contracts["Contracts"]
    ContractsUserManagement["Contracts.UserManagement"]
    ContractsUserManagementValidators["Contracts.UserManagement.Validators"]
    ContractsValidations["Contracts.Validations"]
    Core["Core"]
    Domain["Domain"]
    DomainPrimitives["Domain.Primitives"]
    DomainUserManagement["Domain.UserManagement"]
    Infrastructure["Infrastructure"]
    InfrastructureFramework["Infrastructure.Framework"]
    InfrastructureUserManagement["Infrastructure.UserManagement"]
    Modules["Modules"]
    ModulesInterfaces["Modules.Interfaces"]
    Web["Web"]
    WebFramework["Web.Framework"]
    WebUserManagement["Web.UserManagement"]
    Api --> ApplicationUserManagement
    Api --> ContractsUserManagementValidators
    Api --> ContractsValidations
    Api --> InfrastructureUserManagement
    Api --> Modules
    Api --> Web
    Api --> WebUserManagement
    Application --> ApplicationUserManagementInterfaces
    Application --> Domain
    ApplicationFramework --> DomainPrimitives
    ApplicationFramework --> ModulesInterfaces
    ApplicationUserManagement --> ApplicationUserManagementInterfaces
    ApplicationUserManagement --> Domain
    ApplicationUserManagementInterfaces --> ApplicationFramework
    ApplicationUserManagementInterfaces --> DomainUserManagement
    ContractsUserManagementValidators --> ContractsUserManagement
    ContractsUserManagementValidators --> WebFramework
    ContractsValidations --> Contracts
    ContractsValidations --> WebFramework
    Domain --> DomainPrimitives
    Domain --> ModulesInterfaces
    DomainPrimitives --> Core
    DomainUserManagement --> DomainPrimitives
    Infrastructure --> Application
    Infrastructure --> InfrastructureFramework
    InfrastructureFramework --> DomainPrimitives
    InfrastructureUserManagement --> Infrastructure
    Modules --> Core
    Modules --> ModulesInterfaces
    Web --> Application
    Web --> Contracts
    Web --> WebFramework
    WebFramework --> ApplicationFramework
    WebUserManagement --> ApplicationUserManagementInterfaces
    WebUserManagement --> ContractsUserManagement
    WebUserManagement --> WebFramework
```

[Architecture tests](../../src/HomeInventory/HomeInventory.Tests/Architecture) check the dependencies between the layers.

## Modules

A module registers the services of one part of the application and adds that part to the request pipeline. It implements [`IModule`](../../src/HomeInventory/HomeInventory.Modules.Interfaces/IModule.cs), usually by deriving from [`BaseModule`](../../src/HomeInventory/HomeInventory.Modules.Interfaces/BaseModule.cs):

- `DependsOn<TModule>()` declares a dependency on another module.
- `Flag` is the feature flag of the module. A module is enabled by default.
- `AddServicesAsync` registers services.
- `BuildAppAsync` adds middleware and endpoints.

Modules with endpoints or validators derive from [`BaseModuleWithCarter`](../../src/HomeInventory/HomeInventory.Web.Framework/BaseModuleWithCarter.cs), which registers them with [Carter](https://github.com/CarterCommunity/Carter).

### Startup

[`AppBuilder`](../../src/HomeInventory/HomeInventory.Api/AppBuilder.cs) passes the modules from [`ApplicationModules`](../../src/HomeInventory/HomeInventory.Api/ApplicationModules.cs) to [`ModulesHost`](../../src/HomeInventory/HomeInventory.Modules/ModulesHost.cs):

```mermaid
sequenceDiagram
    participant AppBuilder
    participant ModulesHost
    participant Module as Each loaded module
    AppBuilder->>ModulesHost: AddServicesAsync
    ModulesHost->>ModulesHost: Skip disabled modules and modules that depend on them
    ModulesHost->>ModulesHost: Sort modules by their dependencies
    ModulesHost->>Module: AddServicesAsync
    AppBuilder->>AppBuilder: Build the web application
    AppBuilder->>ModulesHost: BuildApplicationAsync
    ModulesHost->>Module: BuildAppAsync
```

A module comes before the modules that it depends on. The host starts the modules in this order but does not wait for one to finish before it starts the next, so a module must not rely on the finished work of another.

### Adding a module

1. Create a sealed class whose name ends with `Module` and derive it from `BaseModule` or `BaseModuleWithCarter`.
2. Declare the modules it needs with `DependsOn<TModule>()` in the constructor.
3. Add it to `ApplicationModules`.

## Request flow

[User registration](../features/user-registration.md) shows how the layers work together:

```mermaid
sequenceDiagram
    actor Client
    participant Filter as ValidationEndpointFilter
    participant Endpoint as UserManagementCarterModule
    participant Service as UserService
    participant Repository as UserRepository
    participant Database as DatabaseContext
    Client->>Filter: POST /api/users/manage/register
    alt Request is not valid
        Filter-->>Client: 400 with problem details
    else Request is valid
        Filter->>Endpoint: RegisterRequest
        Endpoint->>Service: RegisterCommand
        Service->>Repository: Is the email used?
        alt Email is used
            Service-->>Endpoint: DuplicateEmailError
            Endpoint-->>Client: 409 with problem details
        else Email is free
            Service->>Repository: Add the user
            Repository->>Database: Add the user and its domain events
            Service->>Database: SaveChangesAsync
            Endpoint->>Service: UserIdQuery
            Service-->>Endpoint: UserIdResult
            Endpoint-->>Client: 200 with the user ID
        end
    end
```

- The endpoint shares the repository and the unit of work with the service through [`IScopeAccessor`](../../src/HomeInventory/HomeInventory.Core/IScopeAccessor.cs).
- Use cases return a `Result` or an `IQueryResult` with an `Error` instead of throwing. [`ErrorMappingBuilder`](../../src/HomeInventory/HomeInventory.Web/ErrorHandling/ErrorMappingBuilder.cs) defines the HTTP status code of each error type.

## Persistence

- [`DatabaseContext`](../../src/HomeInventory/HomeInventory.Infrastructure/Persistence/DatabaseContext.cs) uses the in-memory provider of Entity Framework Core. The data is lost when the application stops.
- Each feature adds its tables with an [`IDatabaseConfigurationApplier`](../../src/HomeInventory/HomeInventory.Infrastructure.Framework/Models/Configuration/IDatabaseConfigurationApplier.cs).
- Repositories map aggregates to persistent models and query them with specifications.
- A repository stores the domain events of an aggregate as [`OutboxMessage`](../../src/HomeInventory/HomeInventory.Infrastructure/Persistence/Models/OutboxMessage.cs) in the same unit of work. The events are not published yet.
