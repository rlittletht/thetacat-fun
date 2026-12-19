using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Catfun.Controller.Executors;
using TCore.Logging;

namespace Catfun;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
    }

    [Function("Function1")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req,
        FunctionContext context)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return await Executor.ExecuteGet<string>(
            req,
            context,
            new CorrelationID(),
            _logger,
            async _context =>
            {
                return "Welcome to Azure Functions!";
            });
    }
}