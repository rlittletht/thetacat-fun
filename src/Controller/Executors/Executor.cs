/*----------------------------------------------------------------------------
    %%File: Executor
----------------------------------------------------------------------------*/
using Catfun.Controller.Extensions;
using Catfun.Controller.FunctionAuthentication;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Immutable;
using System.Net;
using System.Security.Claims;
using TCore.Exceptions;
using TCore.Logging;

namespace Catfun.Controller.Executors;

/*----------------------------------------------------------------------------
    %%Class: Executor
    %%Qualified: Catfun.Controller.Executors.Executor
----------------------------------------------------------------------------*/
public class Executor
{
    public delegate Task<U> PostExecuteDelegate<T, U>(ExecutorContext context, T? t);
    public delegate Task CustomizeResponseDelegate<TRet>(HttpResponseData response, TRet ret);
    public delegate Task<U> ExecuteGetDelAsync<U>(ExecutorContext context);

    /*----------------------------------------------------------------------------
        %%Function: BuildResponse
        %%Qualified: Catfun.Controller.Executors.Executor.BuildResponse
    ----------------------------------------------------------------------------*/
    public static async Task<HttpResponseData> BuildResponse<TRet>(
        ILogger? logger,
        HttpRequestData req,
        TRet ret,
        CustomizeResponseDelegate<TRet>? customizeResponse = null,
        HttpStatusCode status = HttpStatusCode.OK)
    {
        HttpResponseData response = req.CreateResponse(status);

        string? origin = req.Origin();

        logger?.LogError($"TriageCat: Building response, origin: {origin}");
        if (origin != null)
        {
            logger?.LogError($"TriageCat: adding Access-Control-Allow-Origin: {origin}");
        }

        response.Headers.Add("Access-Control-Allow-Credentials", "true");

        if (customizeResponse != null)
            await customizeResponse(response, ret);

        await response.WriteAsJsonAsync(ret);

        return response;
    }

    /*----------------------------------------------------------------------------
        %%Function: GetParamsFromPostBody
        %%Qualified: Catfun.Controller.Executors.Executor.GetParamsFromPostBody
    ----------------------------------------------------------------------------*/
    public static async Task<TBody?> GetParamsFromPostBody<TBody>(
        HttpRequestData req,
        CorrelationID crid,
        ILogger? logger) where TBody : class
    {
#if DEBUG
        logger?.LogInformation("executing post");
#endif
        string? jsonRequest = await req.ReadAsStringAsync();
        TBody? body = jsonRequest != null
            ? JsonConvert.DeserializeObject<TBody>(jsonRequest)
            : null;

        return body;
    }

    /*----------------------------------------------------------------------------
        %%Function: ExecutePost
        %%Qualified: Catfun.Controller.Executors.Executor.ExecutePost
    ----------------------------------------------------------------------------*/
    public static async Task<HttpResponseData> ExecutePost<TBody, TRet>(
        HttpRequestData request,
        FunctionContext context,
        CorrelationID crid,
        ILogger? logger,
        PostExecuteDelegate<TBody, TRet> executePost,
        CustomizeResponseDelegate<TRet>? customizeResponse = null)
        where TBody : class
    {
        try
        {
            ImmutableList<Claim> claims = context.Claims() ?? ImmutableList<Claim>.Empty;
            ExecutorContext executorContext = new(
                request,
                context,
                crid,
                logger,
                claims,
                Claims.GetUserIdFromClaims(claims));

            TBody? body = await GetParamsFromPostBody<TBody>(request, crid, logger);
            TRet ret = await executePost(executorContext, body);

            return await BuildResponse(logger, request, ret, customizeResponse);
        }
        catch (TcExcptionAuthenticationFailure exc)
        {
            return await BuildResponse(logger, request, $"unauthorized: {exc.Message}", null, HttpStatusCode.Unauthorized);
        }
        catch (SqlException sqlex)
        {
            return await BuildResponse(logger, request, $"fatal sql exception: {sqlex.Message}", null, HttpStatusCode.InternalServerError);
        }
        catch (TcException tcex)
        {
            return await BuildResponse(logger, request, $"fatal core exception: {tcex.Message}", null, HttpStatusCode.InternalServerError);
        }
        catch (Exception ex)
        {
            return await BuildResponse(logger, request, $"fatal general exception: {ex.Message}", null, HttpStatusCode.InternalServerError);
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: ExecuteGet
        %%Qualified: Catfun.Controller.Executors.Executor.ExecuteGet
    ----------------------------------------------------------------------------*/
    public static async Task<HttpResponseData> ExecuteGet<TRet>(
        HttpRequestData request,
        FunctionContext context,
        CorrelationID crid,
        ILogger? logger,
        ExecuteGetDelAsync<TRet> del,
        CustomizeResponseDelegate<TRet>? customizeResponse = null)
    {
        try
        {
#if DEBUG
            logger?.LogInformation("executing get");
#endif
            ImmutableList<Claim> claims = context.Claims() ?? ImmutableList<Claim>.Empty;
            ExecutorContext executorContext = new(
                request,
                context,
                crid,
                logger,
                claims,
                Claims.GetUserIdFromClaims(claims));

            TRet ret = await del(executorContext);
            return await BuildResponse(logger, request, ret, customizeResponse);
        }
        catch (TcExcptionAuthenticationFailure exc)
        {
            return await BuildResponse(logger, request, $"unauthorized: {exc.Message}", null, HttpStatusCode.Unauthorized);
        }
        catch (SqlException sqlex)
        {
            return await BuildResponse(logger, request, $"fatal sql exception: {sqlex.Message}", null, HttpStatusCode.InternalServerError);
        }
        catch (TcException tcex)
        {
            return await BuildResponse(logger, request, $"fatal core exception: {tcex.Message}", null, HttpStatusCode.InternalServerError);
        }
        catch (Exception ex)
        {
            return await BuildResponse(logger, request, $"fatal general exception: {ex.Message}", null, HttpStatusCode.InternalServerError);
        }
    }
}
