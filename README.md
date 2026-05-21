# TunisInvoice Suite

Application Web **Blazor** de facturation tunisienne (TND, 3 décimales).

## Architecture (3 couches)

| Couche | Projet | Rôle |
|--------|--------|------|
| **UI** | `Web` | Blazor Server — pages, formulaires, graphiques |
| **Services** | `Services` | Entités, interfaces, DTOs, règles métier, analytics |
| **Data** | `Data` | EF Core, repositories, migrations SQLite |

## Lancer

```powershell
dotnet run --project .\Web\Web.csproj
```

## Migrations EF Core

```powershell
dotnet ef migrations add NomMigration --project Data --startup-project Web
dotnet ef database update --project Data --startup-project Web
```

Base SQLite : `Web/tunisinvoice.db` (voir `Web/appsettings.json`).
