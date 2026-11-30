# E-Commerce API

REST API for an e-commerce store, built with ASP.NET Core (.NET 8) and a Clean Architecture layout.

> Status: in progress. The solution structure and the first domain entities are in place. Features below are marked as done or planned.

## Tech stack
- C#, .NET 8, ASP.NET Core Web API
- Swagger / OpenAPI (Swashbuckle)
- Planned: Entity Framework Core, SQL Server, AutoMapper, JWT authentication

## Architecture
The solution is split into four projects:

| Project | Responsibility |
|---|---|
| `E_Commerce.API` | Controllers, startup, configuration |
| `E_Commerce.Application` | Use cases, services, DTOs (planned) |
| `E_Commerce.Domain` | Entities and core business rules |
| `E_Commerce.Infrastructure` | Data access, external services (planned) |

## Features
- [x] Solution structure (4 layers)
- [x] Base entity and `Product` entity
- [ ] EF Core DbContext, migrations, seed data
- [ ] Products API: list with filter, sort, paging; get; create; update; delete
- [ ] Brands and product types
- [ ] Global error handling and validation
- [ ] Authentication and authorization (JWT)
- [ ] Unit tests (xUnit)

## Run locally
Requirements: .NET 8 SDK.

```bash
git clone https://github.com/Muhannadsa3d/E_Commerce-.git
cd E_Commerce-
dotnet run --project E_Commerce.API
```

Swagger UI opens at `https://localhost:<port>/swagger` in the Development environment.

## Author
Muhannad Saad, junior .NET backend developer. GitHub: [@Muhannadsa3d](https://github.com/Muhannadsa3d)
