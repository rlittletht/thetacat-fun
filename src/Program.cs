/*----------------------------------------------------------------------------
    %%File: Program
----------------------------------------------------------------------------*/
using Azure.Monitor.OpenTelemetry.Exporter;
using Catfun.Controller.Middleware;
using Catfun.Database;
using Catfun.Model;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using System.Text;

IHostBuilder hostBuilder = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults(builder =>
    {
        builder.UseMiddleware<FetchOptions>();
        builder.UseMiddleware<JwtValidation>();
    });

string databaseSource = Environment.GetEnvironmentVariable("DatabaseSource") ?? "SQLite";
Session.Database = CatDatabase.InitializeFromEnvironment(databaseSource);

string signingKey = Environment.GetEnvironmentVariable("Auth.SigningKey") ?? "debug-signing-key-not-for-production";
Auth.Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
Auth.Issuer = Environment.GetEnvironmentVariable("Auth.Issuer") ?? "http://localhost";
Auth.Audience = Environment.GetEnvironmentVariable("Auth.Audience") ?? "http://localhost";

if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
{
    hostBuilder.ConfigureServices(services =>
    {
        services.AddOpenTelemetry()
        .UseFunctionsWorkerDefaults()
        .UseAzureMonitorExporter();
    });
}

hostBuilder.Build().Run();
