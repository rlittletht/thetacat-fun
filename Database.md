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

## SQL Interaction Packages

- SQL interaction is built around `TCore.SqlCore`.
- `TCore.SQLiteClient` and `TCore.SqlClient` are underlying provider packages and are usually not referenced directly in query logic.

## Shared Table Helpers

- `src/Database/Shared/BaseGeneralDataTable.cs` provides shared CRUD helper behavior used by table implementations.
- `src/Database/Shared/CatFunSql.cs` contains shared SQL helper utilities, including update-value builders and parted-command execution helpers.
