using System.Security.Claims;

namespace Catfun.Controller.FunctionAuthentication;

public static class Claims
{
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

    public static Guid? GetUserIdFromClaims(IEnumerable<Claim>? claims)
    {
        string? userId = Claims.GetFirstMatchingClaimValue(claims, ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out Guid parsedId))
            return null;

        return parsedId;
    }
}
