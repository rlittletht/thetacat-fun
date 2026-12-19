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
}
