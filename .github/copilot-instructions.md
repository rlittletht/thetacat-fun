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
│   ├── Program.cs      # Application startup and dependency injection setup
│   ├── Function1.cs    # HTTP-triggered Azure Function (template)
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
- Keep one focused change at a time

### Function Structure
- Each function is a public class with a method decorated with `[Function("FunctionName")]`
- Use dependency injection for logger and other services via constructor
- HTTP functions should return `HttpResponseData` or `Task<HttpResponseData>` for isolated-worker compatibility
- Use `ILogger<T>` for structured logging

### Namespace
- Functions are in the `Catfun` namespace

### Nullable & Implicit Usings
- Nullable reference types are enabled (`<Nullable>enable</Nullable>`)
- Implicit usings are enabled (`<ImplicitUsings>enable</ImplicitUsings>`)
- Use non-nullable reference types where appropriate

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
