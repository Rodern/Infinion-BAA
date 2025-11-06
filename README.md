# Infinion - Campaigns API (Assessment)

This repository contains an implementation of the Campaigns API required by the Graduate Trainee Backend Assessment.

What's included
- ASP.NET Core Web API (.NET 8)
- EF Core with support for both SQLite and SQL Server
- FluentValidation validators
- JWT authentication (symmetric key for local testing)
- Swagger UI with Bearer auth support and automatic launch
- Health check endpoint
- Configurable database provider with automatic retries for SQL Server

Quick start (Windows / PowerShell)

1. Restore packages and build

```powershell
dotnet restore
dotnet build
```

2. Apply EF Core migrations (create migrations locally)

```powershell
dotnet tool install --global dotnet-ef --version 8.0.0
dotnet ef migrations add Initial -p CampaignsApi -s CampaignsApi
dotnet ef database update -p CampaignsApi -s CampaignsApi
```

3. Run the API

```powershell
dotnet run --project CampaignsApi
```

4. Open Swagger

Navigate to `https://localhost:7018/swagger` (or URL printed by the app) to explore endpoints. Use the "Authorize" button to provide a JWT token.

## Database Configuration

The API supports both SQLite and SQL Server as database providers. Configure your choice in `appsettings.json`:

```json
{
  "Database": {
    "Provider": "Sqlite"  // or "SqlServer"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=campaigns.db"  // for SQLite
    // For SQL Server use:
    // "DefaultConnection": "Server=localhost;Database=CampaignsDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Database Migrations

For SQLite:

```powershell
# Create initial migration
dotnet ef migrations add InitialCreate -p CampaignsApi -s CampaignsApi

# Apply migrations
dotnet ef database update -p CampaignsApi -s CampaignsApi
```

For SQL Server:

```powershell
# First, ensure Database:Provider is set to "SqlServer" in appsettings.json
# Then create and apply migrations:
dotnet ef migrations add InitialCreateSqlServer -p CampaignsApi -s CampaignsApi -c AppDbContext
dotnet ef database update -p CampaignsApi -s CampaignsApi

# If switching between providers, you may need to:
dotnet ef database update 0  # Revert all migrations
dotnet ef migrations remove  # Remove last migration
```

Troubleshooting Migrations:

- Each provider needs its own set of migrations
- When switching providers, either:
  1. Keep separate migration folders for each provider, or
  2. Remove existing migrations and create new ones for the target provider
- Use `-c AppDbContext` if multiple DbContext classes exist

### SQL Server Notes

- The SQL Server configuration includes automatic retry policies for transient failures
- Default configuration: 5 retries with exponential backoff
- For production, ensure proper SQL Server authentication and TLS settings

### SQLite Notes

- Default database is SQLite file `campaigns.db` in the API project folder
- Suitable for development and testing

## Authentication

- Uses JWT Bearer authentication with symmetric key (for testing)
- For production, replace the symmetric JWT key with a properly managed key (Azure AD or another provider)
- Configure the JWT key in `appsettings.json`

## API Documentation

- Swagger UI automatically launches at application startup
- Access at `/swagger` endpoint
- Includes Bearer token authentication support
- API health check available at `/health` endpoint

## Next Steps (suggested)

- Add unit and integration tests (xUnit + WebApplicationFactory)
- Add CI workflow and Dockerfile
- Add pagination continuation token if necessary
- Implement proper production authentication
- Configure database migrations for production deployment
