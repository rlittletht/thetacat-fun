/*----------------------------------------------------------------------------
    %%File: JwtValidation
----------------------------------------------------------------------------*/
using Catfun.Controller.FunctionAuthentication;
using Catfun.Model;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Catfun.Controller.Middleware;

/*----------------------------------------------------------------------------
    %%Class: JwtValidation
    %%Qualified: Catfun.Controller.Middleware.JwtValidation
----------------------------------------------------------------------------*/
public class JwtValidation : IFunctionsWorkerMiddleware
{
    /*----------------------------------------------------------------------------
        %%Function: DoesFunctionRequireValidation
        %%Qualified: Catfun.Controller.Middleware.JwtValidation.DoesFunctionRequireValidation
    ----------------------------------------------------------------------------*/
    public static bool DoesFunctionRequireValidation(FunctionContext context)
    {
        List<AuthorizeAttribute> attributes = ReflectionHelp.GetCustomAttributesOnClassAndMethod<AuthorizeAttribute>(context);

        if (attributes.Count == 0)
            return false;

        foreach (AuthorizeAttribute attribute in attributes)
        {
            if (attribute.Value)
                return true;
        }

        return false;
    }

    /*----------------------------------------------------------------------------
        %%Function: ClaimsRequired
        %%Qualified: Catfun.Controller.Middleware.JwtValidation.ClaimsRequired
    ----------------------------------------------------------------------------*/
    public static List<(string, string)> ClaimsRequired(FunctionContext context)
    {
        List<(string, string)> claimsRequired = new List<(string, string)>();
        List<AuthorizeAttribute> attributes = ReflectionHelp.GetCustomAttributesOnClassAndMethod<AuthorizeAttribute>(context);

        if (attributes.Count == 0)
            return claimsRequired;

        foreach (AuthorizeAttribute attribute in attributes)
        {
            if (attribute.RequiredClaims != null)
            {
                for (int i = 0; i < attribute.RequiredClaims.Length; i++)
                {
                    string claim = attribute.RequiredClaims[i];
                    string value = attribute.RequiredClaimValues == null || i >= attribute.RequiredClaimValues.Length
                        ? TCoreClaimTypes.ClaimPresent
                        : attribute.RequiredClaimValues[i];
                    claimsRequired.Add((claim, value));
                }
            }
        }

        return claimsRequired;
    }

    /*----------------------------------------------------------------------------
        %%Function: GetJwtTokenFromHeaderOrCookies
        %%Qualified: Catfun.Controller.Middleware.JwtValidation.GetJwtTokenFromHeaderOrCookies
    ----------------------------------------------------------------------------*/
    public static string? GetJwtTokenFromHeaderOrCookies(HttpRequestData request)
    {
        string? authorizationHeader = request.Headers
            .FirstOrDefault(h => h.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
            .Value?.FirstOrDefault();

        if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return authorizationHeader.Substring("Bearer ".Length);

        foreach (IHttpCookie cookie in request.Cookies)
        {
            if (cookie.Name == "jwt")
                return cookie.Value;
        }

        return null;
    }

    /*----------------------------------------------------------------------------
        %%Function: Invoke
        %%Qualified: Catfun.Controller.Middleware.JwtValidation.Invoke
    ----------------------------------------------------------------------------*/
    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        if (DoesFunctionRequireValidation(context))
        {
            HttpRequestData? request = await context.GetHttpRequestDataAsync();
            if (request == null)
            {
                await next(context);
                return;
            }

            if (request.Method == "OPTIONS")
                throw new InvalidOperationException("OPTIONS should be handled by FetchOptions middleware.");

            ILogger? logger = context.GetLogger("JwtValidationMiddleware");
            string? token = GetJwtTokenFromHeaderOrCookies(request);
            if (token == null)
            {
                logger?.LogWarning("No valid Authorization header or jwt cookie found.");
                DenyRequest(context, request, "Authorization header missing or incorrect.");
                return;
            }

            ClaimsPrincipal? principal = ValidateJwtToken(token, out SecurityToken? _, logger);
            if (principal == null)
            {
                DenyRequest(context, request, "Invalid or expired token.");
                return;
            }

            context.Items["Claims"] = principal.Claims.ToImmutableList();

            List<(string, string)> claimsRequired = ClaimsRequired(context);
            foreach ((string, string) claimRequirement in claimsRequired)
            {
                if (!Catfun.Controller.FunctionAuthentication.Claims.DoesClaimContain(principal.Claims, claimRequirement.Item1, claimRequirement.Item2))
                {
                    DenyRequest(context, request, $"Missing required claim: {claimRequirement.Item1}({claimRequirement.Item2})");
                    return;
                }
            }
        }

        await next(context);
    }

    /*----------------------------------------------------------------------------
        %%Function: ValidateJwtToken
        %%Qualified: Catfun.Controller.Middleware.JwtValidation.ValidateJwtToken
    ----------------------------------------------------------------------------*/
    private ClaimsPrincipal? ValidateJwtToken(string token, out SecurityToken? validatedToken, ILogger? logger)
    {
        validatedToken = null;
        try
        {
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            TokenValidationParameters validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = Auth.Issuer,
                ValidAudience = Auth.Audience,
                IssuerSigningKey = Auth.Key
            };

            return tokenHandler.ValidateToken(token, validationParameters, out validatedToken);
        }
        catch (SecurityTokenException exception)
        {
            logger?.LogWarning($"Token validation failed: {exception.Message}");
            return null;
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: DenyRequest
        %%Qualified: Catfun.Controller.Middleware.JwtValidation.DenyRequest
    ----------------------------------------------------------------------------*/
    private void DenyRequest(FunctionContext context, HttpRequestData request, string reason)
    {
        HttpResponseData response = request.CreateResponse(System.Net.HttpStatusCode.Unauthorized);
        response.WriteString($"Unauthorized: {reason}");
        context.GetInvocationResult().Value = response;
    }
}
