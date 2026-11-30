# E-Commerce API

REST API for an online clothing store, built with ASP.NET Core (.NET 8) and a 4-layer Clean Architecture.

> Status: in progress. Catalog, basket and user registration/login work. The login token is still a placeholder (JWT is not implemented yet), and the catalog seed data is not in the repository yet. See [Known limitations](#known-limitations).

## Features
- **Products**: paging, filtering by brand and type, search by name, sorting (name or price, ascending or descending), get by id, list brands and types
- **Basket**: create/update, get and delete a customer basket, stored in Redis (expires after 7 days by default)
- **Identity**: register and login with ASP.NET Core Identity (separate database), roles `Admin` and `SuperAdmin`
- **Response caching**: custom `[RedisCash]` action filter that caches GET responses in Redis for 60 seconds (used on the products list)
- **Specification pattern** for queries, **Generic Repository** and **Unit of Work**
- **AutoMapper** for DTO mapping, **Result/Error** pattern for service responses
- EF Core migrations for both databases, applied automatically on startup
- Swagger UI

## Tech stack
C#, .NET 8, ASP.NET Core Web API, Entity Framework Core 8, SQL Server, ASP.NET Core Identity, Redis (StackExchange.Redis), AutoMapper, Swagger (Swashbuckle)

## Architecture
| Project | Responsibility |
|---|---|
| `E_Commerce.Domain` | Entities, repository / unit of work / specification contracts |
| `E_Commerce.Application` | Services, DTOs, mapping profiles, specifications, result types |
| `E_Commerce.Infrastructure` | EF Core DbContexts and migrations, repositories, Redis, Identity, data seeding |
| `E_Commerce.API` | Controllers, filters, startup and configuration |

Dependencies point inward: API -> Infrastructure -> Application -> Domain.

## Requirements
- .NET 8 SDK
- SQL Server (LocalDB or a full instance)
- Redis running on `localhost:6379`

## Run locally
1. Clone the repository and open `E_Commerce.slnx` in Visual Studio 2022 (or use the CLI).
2. Check the connection strings in `E_Commerce.API/appsettings.json` (`DefaultConnection`, `IdentityConnection`, `RedisConnection`) and change them for your machine if needed.
3. Start Redis.
4. Run the `E_Commerce.API` project (profile `https`).
5. Open Swagger at `https://localhost:7046/swagger`.

The databases are created and migrated automatically on first run.

## Main endpoints
| Method | Route | Description |
|---|---|---|
| GET | `/api/products` | List products. Query: `brandId`, `typeId`, `searchValue`, `sort`, `pageIndex`, `pageSize` (max 10) |
| GET | `/api/products/{id}` | Get one product |
| GET | `/api/products/brands` | List brands |
| GET | `/api/products/types` | List product types |
| GET | `/api/baskets/{id}` | Get a basket |
| POST | `/api/baskets` | Create or update a basket |
| DELETE | `/api/baskets/{id}` | Delete a basket |
| POST | `/api/authentication/register` | Register a user |
| POST | `/api/authentication/login` | Login |

## Known limitations
- The token returned by login and register is a placeholder string. JWT authentication and `[Authorize]` are not implemented yet.
- The catalog seed files (brands, types, products) and product images are not in the repository yet, so a fresh clone starts with an empty catalog.
- No automated tests yet.

## Roadmap
- [ ] JWT authentication and authorization
- [ ] Include seed data and product images in the repository
- [ ] Unit tests (xUnit)
- [ ] Orders and checkout
- [ ] Docker Compose for SQL Server and Redis

## Author
Muhannad Saad, junior .NET backend developer. GitHub: [@Muhannadsa3d](https://github.com/Muhannadsa3d)
