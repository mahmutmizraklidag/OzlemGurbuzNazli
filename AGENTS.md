# Repository Guidelines

## Project Structure & Module Organization

This repository contains a single ASP.NET Core MVC application. The solution file is `OzlemGurbuzNazli.slnx`, and the web project lives in `OzlemGurbuzNazli/`. MVC controllers are split between public controllers in `Controllers/` and admin-area controllers in `Areas/admin/Controllers/`. Razor views follow the matching MVC layout under `Views/` and `Areas/admin/Views/`. Entity Framework Core context and migrations are in `Data/` and `Migrations/`; domain entities are in `Entities/`; shared view models are in `Models/`. Static assets, vendor libraries, images, CSS, JavaScript, and SCSS are under `wwwroot/`.

## Build, Test, and Development Commands

- `dotnet restore OzlemGurbuzNazli.slnx` restores NuGet packages.
- `dotnet build OzlemGurbuzNazli.slnx` compiles the application.
- `dotnet run --project OzlemGurbuzNazli/OzlemGurbuzNazli.csproj` runs the site locally using `Properties/launchSettings.json`.
- `dotnet ef database update --project OzlemGurbuzNazli/OzlemGurbuzNazli.csproj` applies EF Core migrations to the configured SQL Server database.

No test project is currently present. Add one before relying on automated test commands.

## Coding Style & Naming Conventions

Use standard C# conventions: four-space indentation, PascalCase for types, controllers, actions, properties, and public members; camelCase for local variables and private parameters. Keep nullable reference types enabled and avoid suppressing nullability without a clear reason. Name controllers with the `Controller` suffix and Razor view folders after their controller names. Keep admin-only MVC code inside `Areas/admin/`.

## Testing Guidelines

When adding tests, prefer a separate project such as `OzlemGurbuzNazli.Tests/` and name test classes after the unit under test, for example `ServicesControllerTests`. Use descriptive test method names that state the behavior being verified. Cover controller actions, data mapping, validation, and EF query behavior before changing public routes or admin workflows.

## Commit & Pull Request Guidelines

Recent commits use short, direct messages such as `Add project files.` and `upt`; prefer clearer imperative messages, for example `Add service FAQ relation`. Pull requests should include a concise summary, database migration notes when applicable, manual test steps, and screenshots for visible UI changes. Link related issues and call out changes to `appsettings*.json` or connection-string requirements without committing secrets.

## Security & Configuration Tips

Database and mail settings come from configuration files and should be overridden with user secrets, environment variables, or deployment settings outside source control. Do not commit real credentials, SMTP passwords, production connection strings, or uploaded private media.
