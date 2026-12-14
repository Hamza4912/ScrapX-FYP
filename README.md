# ScrapX.API

Backend API for **ScrapX**, a multi-tier scrap marketplace that connects
customers, neighborhood shops, regional yards and industrial buyers.

## Tech stack

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core (database-first) with SQL Server
- JWT authentication with role-based authorization
- RFC 9457 `ProblemDetails` for consistent error responses

## Getting started

**Prerequisites:** .NET 10 SDK, SQL Server (Express is fine), SSMS.

1. **Create the database** by running `database/scrapx_schema.sql` in SSMS.
2. **Configure the app:** copy `ScrapX/appsettings.Development.example.json` to
   `ScrapX/appsettings.Development.json` and fill in your values
   (connection string, JWT key of at least 32 characters, admin seed credentials).
3. **Run:**
   ```bash
   cd ScrapX
   dotnet run
   ```
4. A default admin account is created on first start from the `AdminSeed` settings.

## Project structure

```
ScrapX/
  Controllers/   HTTP endpoints (thin)
  Services/      Business logic
  DTOs/          Request and response models
  Data/          EF Core context, entities, seeding
  Common/        Roles, AppException, global exception handler
  Helpers/       Small shared utilities
database/        SQL Server schema and seed script
```

## Modules

- [x] Database layer (EF Core scaffold)
- [x] Authentication (register, login, JWT)
- [x] Admin seeding and role-based authorization
- [x] Global exception handling
- [ ] Material categories
- [ ] Business profiles and verification
- [ ] Scrap requests, matching and offers
- [ ] Inventory and bulk listings
- [ ] Ratings, reports and admin analytics
- [ ] Voice listing and recommendations

## Workflow

- One feature branch per module: `feature/<name>`, `fix/<name>`, `docs/<name>`
- Conventional commits: `feat:`, `fix:`, `refactor:`, `docs:`, `chore:`
- Changes reach `main` through pull requests