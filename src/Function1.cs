/*----------------------------------------------------------------------------
    %%File: Function1
----------------------------------------------------------------------------*/
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Catfun.Controller.Executors;
using TCore.Logging;

namespace Catfun;

/*----------------------------------------------------------------------------
    %%Class: Function1
    %%Qualified: Catfun.Function1
----------------------------------------------------------------------------*/
public class Function1
{
    private readonly ILogger<Function1> m_logger;

    /*----------------------------------------------------------------------------
        %%Function: Function1
        %%Qualified: Catfun.Function1.Function1
    ----------------------------------------------------------------------------*/
    public Function1(ILogger<Function1> logger)
    {
        m_logger = logger;
    }

    /*----------------------------------------------------------------------------
        %%Function: Run
        %%Qualified: Catfun.Function1.Run
    ----------------------------------------------------------------------------*/
    [Function("Function1")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req,
        FunctionContext context)
    {
        m_logger.LogInformation("C# HTTP trigger function processed a request.");
        return await Executor.ExecuteGet<string>(
            req,
            context,
            new CorrelationID(),
            m_logger,
            async executorContext =>
            {
                return "Welcome to Azure Functions!";
            });
    }
}