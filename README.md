# PaymentSystem

## Architecture Overview

PaymentSystem is a modular .NET 9 solution using Clean Architecture principles:
- **Api**: ASP.NET Core Web API, exposes endpoints and handles HTTP requests.
- **Application**: Contains business logic, MediatR commands/queries, FluentValidation, and DTOs.
- **Core**: Domain entities and enums (e.g., Payment, Currency, PaymentStatus).
- **Infrastructure**: Data access, Entity Framework Core DbContext, migrations, and repository implementations.

### Layered Design
- **Api** depends on Application and Infrastructure.
- **Application** depends on Core and Infrastructure.
- **Infrastructure** depends on Core.

## Database Setup

The solution uses SQL Server LocalDB for development. Entity Framework Core is used for migrations and data access.

### Example EF Migration Command
Run this in the Package Manager Console to create a migration:

```
dotnet ef migrations add CreateDBAndTables --project PaymentSystem.Infrastructure --startup-project PaymentSystem.Api
```

## Running the Solution

1. Ensure you have .NET 9 SDK installed.
2. Update your connection string in `appsettings.Development.json` if needed.
3. Run database migrations:
   ```
dotnet ef database update --project PaymentSystem.Infrastructure --startup-project PaymentSystem.Api
   ```
4. Start the API:
   ```
dotnet run --project PaymentSystem.Api
   ```

## Example API Request

### Create Payment (POST /payments)

Use the following cURL command to create a payment:

```
curl -X POST "http://localhost:5154/payments" \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -H "ReferenceId: <your-guid-here>" \
  -d '{
    "amount": 100.00,
    "currency": 1
}'
```

- Replace `<your-guid-here>` with a new GUID for each request to satisfy idempotency.
- `amount`: Must be greater than zero.
- `currency`: Must be a valid value from the `Currency` enum (e.g., 1 for Php, 2 for Usd).

## Testing

- Use the provided `.http` file or cURL to test endpoints.
- Validation and idempotency are handled by middleware and FluentValidation.

---

For further details, see the source code and comments in each project.
