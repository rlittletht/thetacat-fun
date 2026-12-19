# ThetaCat Fun - Copilot Instructions

## Project Overview

This is the Azure Functions backend for the ThetaCat client. It's a serverless C# application running on the Azure Functions Workers runtime (v4), targeting .NET 10.0. The project serves as the core backend infrastructure for ThetaCat services.

## Build & Development

### Prerequisites
- .NET SDK 10.0 or later
- Azure Functions Core Tools (for local development)
- Visual Studio or Visual Studio Code with C# extensions

### Building
```bash
# Build the project
dotnet build

# Clean before build
dotnet clean && dotnet build
```

### Running Locally
```bash
# Run the Azure Functions locally
dotnet run

# The function app runs on http://localhost:7123 by default
# See Properties/launchSettings.json for configuration
```

### Debugging
- Open the project in Visual Studio and use the standard debugger
- Set breakpoints in Function1.cs or Program.cs
- Press F5 to start debugging with the local Functions runtime

## Project Structure

```
thetacat-fun/
├── src/
│   ├── Controller/     # controller classes for handling core function dispatch, http requests, and response formatting
│   |   ├── Executors/       # classes responsible for executing functions
|   │   ├── Extensions/      # extension methods and helper classes
|   │   ├── FunctionAuthentication/  # classes related to function authentication
│   |   └── Middleware/      # custom middleware classes for request/response processing
│   ├── Database/       # Database layer, providing abstracted access to data. Separated by backend type (e.g. SQL, SQLite, Shared)
│   ├── Functions/       # Azure Function classes
│   ├── Model/          # classes for querying and manipulating data (often via Database)
│   ├── Types/          # all public types
│   |   ├── Model /      # public model types used in this service
│   |   └── Wire/      # public wire types used in this service
│   ├── Program.cs      # Application startup and dependency injection setup
|── CatFun.csproj       # Project file with framework/package references
├── host.json           # Azure Functions host configuration (OpenTelemetry enabled)
├── Properties/         # Configuration and launch settings
├── bin/                # Build output
└── obj/                # Build artifacts
```

## Key Technologies & Configuration

### Azure Functions Workers v4
- Uses the newer isolated worker model (not in-process)
- Entry point: `src/Program.cs`, using `HostBuilder` and `ConfigureFunctionsWorkerDefaults()`
- Uses `HttpRequestData` and `HttpResponseData` for HTTP trigger functions

### OpenTelemetry & Monitoring
- Application Insights integration enabled when `APPLICATIONINSIGHTS_CONNECTION_STRING` is set
- OpenTelemetry is configured in `Program.cs` with Azure Monitor exporter
- Uses `telemetryMode: "OpenTelemetry"` in host.json

### HTTP Triggers
- Functions use `HttpTrigger` attributes with authorization levels
- Supports GET and POST by default
- Current template function (Function1) accepts both methods at authorization level Anonymous

## Code Conventions

### C# Style
- Use the same C# coding conventions as the TriageCat Azure Functions project
- Do not use `var`; declare variables with explicit types
- Prefer explicit, descriptive types and names
- Keep one focused change at a time unless it is necessary to address related concerns together or directed otherwise

### Function Structure
- Each function is a public class with a method decorated with `[Function("FunctionName")]`
- Use dependency injection for logger and other services via constructor
- HTTP functions should return `HttpResponseData` or `Task<HttpResponseData>` for isolated-worker compatibility
- Use `ILogger<T>` for structured logging

### Namespace
- The root namespace for the project is `Catfun`. All other namespaces should follow the pattern `Catfun.SubNamespace`
- Each subdirectory in the project (excepting src) should append a SubNamespace

### Nullable & Implicit Usings
- Nullable reference types are enabled (`<Nullable>enable</Nullable>`)
- Implicit usings are enabled (`<ImplicitUsings>enable</ImplicitUsings>`)
- Use non-nullable reference types where appropriate

### Naming conventions
With the exception of wire protocol types, follow the naming conventions outlined below.

- Use PascalCase for class and method names
- Use camelCase for local variables and parameters
- Prefix private fields with an m and an underscore (m_)
- Use descriptive names that convey the purpose of the variable or method
- Avoid redundant prefixes in C# filenames (for example, do not add `Cat` when the namespace/folder already provides that context)
- Generally do not repeat folder names in `.cs` filenames
- Use a 1:1 mapping between a class and its `.cs` file; class name and filename must match
- Avoid redundant suffixes like `Queries` for database code; use concise names like `Auth` and `Claims` unless a suffix adds clear meaning

### Class Properties
- Data should be stored in private members (m_ prefix) and accessed via public getter and setter methods
- For non-wire classes, do not store mutable state in public fields or auto-properties; use private backing members with guarded public accessors
- Exception: wire types and model types that directly correspond to wire types may use public properties for serialization and mapping
- Before finalizing a change, verify each touched class follows this rule

### Public Types
- Place all public types in the `Types.Model` or `Types.Wire` as appropriate
- Use PascalCase for type names
- For Wire Types, **use camel case for members** (this is consistent with typical JSON naming conventions and is an exception to the C# naming conventions)
- Keep types focused and cohesive, representing a single concept or entity
- Model types should have a parameterless constructor and public setters for all members
- Wire types should have public properties with camel case naming and should be serializable to JSON
- Types should provide static methods for creation from the associated wire type (`CreateFromWire(WireType wire)` or `CreateFromModel(ModelType model)`) and a `ToWire()` or `ToModel()` getter for conversion back to the wire type)

### File, Class, and Method headers
Each file, class, and method implementation should have a header comment:
```csharp
    /*----------------------------------------------------------------------------
        %%Function: <function name>
        %%Qualified: <fully qualified function name>
    ----------------------------------------------------------------------------*/
```

(replace function with class or file as appropriate).  Files have no Qualified field. The header for file should be the first thing in the file.

Example:
```csharp
    /*----------------------------------------------------------------------------
        %%Function: CreateUserAsync
        %%Qualified: CatFun.Functions.UserFunctions.CreateUserAsync

        Create a new user and return the user ID
    ----------------------------------------------------------------------------*/
```

Descriptions should be brief unless the implementation is overly complex and non-obvious.

If the name of the object clearly conveys its purpose, the description should be empty with
no empty lines.

If a function/class name includes domain-specific, project-specific, or non-standard terms that a new contributor may not immediately understand, add a brief header description that defines those terms and the function’s intent.

Do not repeatedly define terms that are already common and well-understood throughout this project (for example, `Rex` or `Cat`).

Do not add function headers for single-line implementations (for example, one-line constructors or trivial passthrough methods).
## Common Tasks

### Adding a New Function
1. Create a new `.cs` file in the `src` directory
2. Use the same pattern as `Function1.cs`:
   - Inject `ILogger<YourFunctionName>` via constructor
   - Add `[Function("YourFunctionName")]` attribute
   - Implement HTTP trigger with appropriate triggers and authorization
   - Return `HttpResponseData` or `Task<HttpResponseData>` for responses

### Environment Configuration
- Local settings: Use `local.settings.json` (not committed to repo)
- Production secrets: Configure in Azure Function App settings
- Read secrets in code: `Environment.GetEnvironmentVariable("KEY_NAME")`

### Dependencies
- Core dependencies: Microsoft.Azure.Functions.Worker and extensions
- OpenTelemetry: Configured via `Microsoft.Azure.Functions.Worker.OpenTelemetry`
- Update packages via `.csproj` and run `dotnet restore`

### SQL Implementation Pattern
- For SQL provider implementations, use the generic `Invoke` / `VoidInvoke` pattern (as in TriageCat `SqlDatabase.cs`) to route calls to shared implementations and centralize connection lifecycle handling.
