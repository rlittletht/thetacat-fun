# Database Layer

## Current Scope

This project will support:

- **SQLite** for local debugging environments
- **Azure SQL** for production environments

The local debugging database source is controlled through `local.settings.json` (`Values.DatabaseSource`). Secrets and connection strings are managed in environment settings and are not documented here.

## Access Pattern

- The application accesses data through `ICatDatabase`.
- `CatDatabase.InitializeFromEnvironment(string databaseSource)` is the entry point for selecting a provider implementation.
- Current provider placeholders:
  - `CatSQLiteDatabase`
  - `CatSqlDatabase`

## Implementation Guidance

- Keep provider-neutral query logic in shared database code whenever possible.
- Keep provider-specific behavior inside the provider implementations (`Sql` and `SQLite` namespaces).
- Expand `ICatDatabase` first, then implement methods in both providers.
