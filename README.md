# Dikshith Stationary ServiceHub

.NET 10 Stationary products project with a `.slnx` solution, MongoDB seed data, JWT authentication, HTTPS-ready Docker containers, and a working Razor dashboard.

## Project Layout

- `Stationary.slnx` - .NET solution file.
- `src/Stationary.DMO` - MongoDB persistence model only.
- `src/Stationary.DTO` - API contracts and route constants only.
- `src/Stationary.Context` - MongoDB context and repository.
- `src/Stationary.ServiceHub` - ASP.NET Core Razor dashboard and REST APIs.
- `mongo-init` - MongoDB database, index, and seed rows.

```mermaid
flowchart LR
    Client["Browser / Postman / Another Module"]
    Hub["Stationary.ServiceHub\nRazor dashboard + REST + JWT"]
    DTO["Stationary.DTO\nRequest/response contracts"]
    Context["Stationary.Context\nRepository + Mongo context"]
    DMO["Stationary.DMO\nMongo document model"]
    Mongo["MongoDB\n dikshith_stationary.stationary_items"]

    Client -->|HTTPS + JSON + Bearer JWT| Hub
    Hub --> DTO
    Hub --> Context
    Context --> DMO
    Context --> Mongo
```

## Run With Docker

Create the local HTTPS certificate once:

```powershell
.\scripts\create-dev-cert.ps1
```

Use `.\scripts\create-dev-cert.ps1 -Trust` from your own terminal if you want Windows/browser trust prompts for the development certificate.

Start the app and MongoDB:

```powershell
docker compose up --build
```

Open:

- Dashboard: `https://localhost:7443`
- HTTP redirect entry: `http://localhost:8081`
- MongoDB host port: `localhost:27018`

The dashboard login is prefilled:

- Client ID: `dikshith-stationary-dashboard`
- Client secret: `stationary-demo-secret`

## Run Without Docker

Start MongoDB with Compose, then run the web project:

```powershell
docker compose up stationary-mongodb
dotnet restore Stationary.slnx --configfile NuGet.Config
dotnet run --project src\Stationary.ServiceHub\Stationary.ServiceHub.csproj --launch-profile https
```

## API Summary

Anonymous:

- `GET /`
- `GET /health`
- `GET /api/info`
- `POST /api/auth/token`

JWT protected:

- `GET /api/stationary/items`
- `GET /api/stationary/items/{id}`
- `POST /api/stationary/items`
- `PUT /api/stationary/items/{id}`
- `DELETE /api/stationary/items/{id}`
- `GET /api/stationary/partner-catalog`
- `POST /api/stationary/partner-requests`

`requests.http` contains ready-to-run HTTP examples for token generation, inventory listing, and partner-module calls.

## MongoDB Seed Fields

The seed rows use Stationary-specific fields:

- `catalogCode`
- `shelfLabel`
- `stationaryType`
- `materialGrade`
- `writingSpec`
- `formatSize`
- `bundleCount`
- `shadeSet`
- `rackSlot`
- `restockFloor`
- `availableUnits`
- `retailRupees`
- `examKitReady`
- `lastCheckedUtc`

## GitHub Push

Create your GitHub repository named `Stationary`, then run:

```powershell
git init
git add .
git commit -m "Create Dikshith Stationary ServiceHub"
git branch -M main
git remote add origin https://github.com/<your-user>/Stationary.git
git push -u origin main
```
