/*----------------------------------------------------------------------------
    %%File: Claims
----------------------------------------------------------------------------*/
using System.Security.Claims;

namespace Catfun.Controller.FunctionAuthentication;

/*----------------------------------------------------------------------------
    %%Class: Claims
    %%Qualified: Catfun.Controller.FunctionAuthentication.Claims
----------------------------------------------------------------------------*/
public static class Claims
{
    /*----------------------------------------------------------------------------
        %%Function: GetFirstMatchingClaimValue
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.GetFirstMatchingClaimValue
    ----------------------------------------------------------------------------*/
    public static string GetFirstMatchingClaimValue(IEnumerable<Claim>? claims, string claimRequest)
    {
        if (claims != null)
        {
            foreach (Claim claim in claims)
            {
                if (claim.Type == claimRequest)
                    return claim.Value;
            }
        }

        return string.Empty;
    }

    /*----------------------------------------------------------------------------
        %%Function: GetUserIdFromClaims
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.GetUserIdFromClaims
    ----------------------------------------------------------------------------*/
    public static Guid? GetUserIdFromClaims(IEnumerable<Claim>? claims)
    {
        string? userId = Claims.GetFirstMatchingClaimValue(claims, ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out Guid parsedId))
            return null;

        return parsedId;
    }

    /*----------------------------------------------------------------------------
        %%Function: GetEmailFromClaims
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.GetEmailFromClaims
    ----------------------------------------------------------------------------*/
    public static string? GetEmailFromClaims(IEnumerable<Claim>? claims)
    {
        return Claims.GetFirstMatchingClaimValue(claims, ClaimTypes.Email);
    }

    /*----------------------------------------------------------------------------
        %%Function: GetMatchingClaimValues
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.GetMatchingClaimValues
    ----------------------------------------------------------------------------*/
    public static string[] GetMatchingClaimValues(IEnumerable<Claim>? claims, string claimRequest)
    {
        List<string> values = new List<string>();
        if (claims != null)
        {
            foreach (Claim claim in claims)
            {
                if (claim.Type == claimRequest)
                    values.Add(claim.Value);
            }
        }

        return values.ToArray();
    }

    /*----------------------------------------------------------------------------
        %%Function: DoesClaimContain
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.DoesClaimContain
    ----------------------------------------------------------------------------*/
    public static bool DoesClaimContain(IEnumerable<Claim>? claims, string claimRequest, string check)
    {
        if (claims != null)
        {
            foreach (Claim claim in claims)
            {
                if (claim.Type == claimRequest)
                {
                    if (check == TCoreClaimTypes.ClaimPresent || claim.Value == check)
                        return true;
                }
            }
        }

        return false;
    }

    /*----------------------------------------------------------------------------
        %%Function: ParseGuidOrNull
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.ParseGuidOrNull
    ----------------------------------------------------------------------------*/
    public static Guid? ParseGuidOrNull(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        if (!Guid.TryParse(value, out Guid parsedGuid))
            throw new Catfun.Controller.TcExcptionInvalidArgument($"invalid guid: {value}");

        return parsedGuid;
    }
}
