# Infinion - Campaigns API (Assessment)

This repository contains a starter implementation for the Campaigns API required by the Graduate Trainee Backend Assessment.

What's included
- ASP.NET Core Web API (.NET 8)
- EF Core (SQLite) DbContext and Campaign model
- FluentValidation validators
- JWT authentication (symmetric key for local testing)
- Swagger UI with Bearer auth support
- Health check endpoint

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

Navigate to `https://localhost:5001/swagger` (or URL printed by the app) to explore endpoints. Use the "Authorize" button to provide a JWT token.

Notes
- The default database is SQLite file `campaigns.db` in the API project folder. Change connection string in `CampaignsApi/appsettings.json`.
- For production use, replace the symmetric JWT key with a properly managed key (Azure AD or another provider).

Next steps (suggested)
- Add unit and integration tests (xUnit + WebApplicationFactory)
- Add CI workflow and Dockerfile
- Add pagination continuation token if necessary
# Infinion-BAA