/*----------------------------------------------------------------------------
    %%File: Auth
----------------------------------------------------------------------------*/
using Catfun.Controller.Executors;
using Catfun.Controller.FunctionAuthentication;
using Catfun.Types.Wire;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using TCore.Logging;

namespace Catfun.Functions;

/*----------------------------------------------------------------------------
    %%Class: Auth
    %%Qualified: Catfun.Functions.Auth
----------------------------------------------------------------------------*/
public class Auth
{
    /*----------------------------------------------------------------------------
        %%Function: GetAuthInfo
        %%Qualified: Catfun.Functions.Auth.GetAuthInfo
    ----------------------------------------------------------------------------*/
    [Authorize(RequiredClaims = [System.Security.Claims.ClaimTypes.NameIdentifier])]
    [Function("GetAuthInfo")]
    public async Task<HttpResponseData> GetAuthInfo(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "auth/GetAuthInfo")]
        HttpRequestData request,
        FunctionContext context)
    {
        return await Executor.ExecuteGet<LoginResult>(
            request,
            context,
            new CorrelationID(),
            null,
            async executorContext =>
            {
                if (executorContext.UserId == null)
                    throw new Catfun.Controller.TcExcptionAuthenticationFailure("user is not authenticated");

                return Catfun.Model.Auth.GetAuthInfoFromUser(
                    executorContext.CorrelationId,
                    executorContext.UserId.Value,
                    executorContext.Claims);
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: Logout
        %%Qualified: Catfun.Functions.Auth.Logout
    ----------------------------------------------------------------------------*/
    [Function("Logout")]
    public async Task<HttpResponseData> Logout(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", "options", Route = "auth/Logout")]
        HttpRequestData request,
        FunctionContext context)
    {
        return await Executor.ExecuteGet<string>(
            request,
            context,
            new CorrelationID(),
            null,
            async _ => "Logged out",
            async (response, _) =>
            {
                response.Headers.Add("Set-Cookie", "jwt=;path=/;secure;samesite=none;httponly;expires=01 Jan 1970 00:00:00 GMT");
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: SetJwtCookieOnSuccessfulLogin
        %%Qualified: Catfun.Functions.Auth.SetJwtCookieOnSuccessfulLogin
    ----------------------------------------------------------------------------*/
    private static void SetJwtCookieOnSuccessfulLogin(HttpResponseData response, string? jwt, DateTime? expires)
    {
        if (jwt == null || expires == null)
            return;

        response.Headers.Add("Set-Cookie", $"jwt={jwt};path=/;secure;samesite=none;httponly;expires={expires:R}");
    }

    /*----------------------------------------------------------------------------
        %%Function: Login
        %%Qualified: Catfun.Functions.Auth.Login
    ----------------------------------------------------------------------------*/
    [Function("Login")]
    public async Task<HttpResponseData> Login(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "options", Route = "auth/Login")]
        HttpRequestData request,
        FunctionContext context)
    {
        string? jwt = null;
        DateTime? expires = null;

        return await Executor.ExecutePost<LoginParams, LoginResult>(
            request,
            context,
            new CorrelationID(),
            null,
            async (executorContext, login) =>
            {
                return Catfun.Model.Auth.Login(executorContext.CorrelationId, login, out jwt, out expires);
            },
            async (response, _) =>
            {
                SetJwtCookieOnSuccessfulLogin(response, jwt, expires);
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateAuthUser
        %%Qualified: Catfun.Functions.Auth.CreateAuthUser
    ----------------------------------------------------------------------------*/
    [Function("CreateAuthUser")]
    public async Task<HttpResponseData> CreateAuthUser(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "options", Route = "auth/CreateAuthUser")]
        HttpRequestData request,
        FunctionContext context)
    {
        return await Executor.ExecutePost<Catfun.Types.Wire.Auth.CreateAuthUserParam, Catfun.Types.Wire.Auth.CreateAuthUserResult>(
            request,
            context,
            new CorrelationID(),
            null,
            async (executorContext, createParams) =>
            {
                Catfun.Types.Model.Auth.CreateAuthUserParam modelParams =
                    Catfun.Types.Model.Auth.CreateAuthUserParam.CreateFromWire(createParams!);
                Catfun.Types.Model.Auth.CreateAuthUserResult result =
                    Catfun.Model.Auth.CreateAuthUser(executorContext.CorrelationId, modelParams);
                return result.ToWire();
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateAuthUserWithProfile
        %%Qualified: Catfun.Functions.Auth.CreateAuthUserWithProfile
    ----------------------------------------------------------------------------*/
    [Function("CreateAuthUserWithProfile")]
    public async Task<HttpResponseData> CreateAuthUserWithProfile(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", "options", Route = "auth/CreateAuthUserWithProfile")]
        HttpRequestData request,
        FunctionContext context)
    {
        return await Executor.ExecutePost<Catfun.Types.Wire.Auth.CreateAuthUserWithProfileParam, Catfun.Types.Wire.Auth.CreateAuthUserResult>(
            request,
            context,
            new CorrelationID(),
            null,
            async (executorContext, createParams) =>
            {
                Catfun.Types.Model.Auth.CreateAuthUserWithProfileParam modelParams =
                    Catfun.Types.Model.Auth.CreateAuthUserWithProfileParam.CreateFromWire(createParams!);
                Catfun.Types.Model.Auth.CreateAuthUserResult result =
                    Catfun.Model.Auth.CreateAuthUserWithProfile(executorContext.CorrelationId, modelParams);
                return result.ToWire();
            });
    }
}
