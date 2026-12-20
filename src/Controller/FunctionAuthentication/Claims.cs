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
        %%Function: GetCatalogIdFromClaims
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.GetCatalogIdFromClaims
    ----------------------------------------------------------------------------*/
    public static Guid? GetCatalogIdFromClaims(IEnumerable<Claim>? claims)
    {
        string? catalogId = Claims.GetFirstMatchingClaimValue(claims, TCoreClaimTypes.CatalogId);

        if (!Guid.TryParse(catalogId, out Guid parsedId))
            return null;

        return parsedId;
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
        %%Function: VerifyAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyAccess(
        IReadOnlyCollection<Claim>? claimsProvided,
        Guid id,
        string claimTypeForId,
        string claimTypeForAccess,
        string claimCheck)
    {
        if (claimsProvided == null)
            throw new Catfun.Controller.TcExcptionAuthenticationFailure("no claims provided");

        List<Claim> claims = new List<Claim>(claimsProvided);
        // there can be only one catalogId that we have catalog claims for
        Guid myId = Guid.Parse(Claims.GetFirstMatchingClaimValue(claims, claimTypeForId));

        if (myId == id)
        {
            if (!Claims.DoesClaimContain(claims, claimTypeForAccess, claimCheck))
                throw new Catfun.Controller.TcExcptionAuthenticationFailure($"no access to {claimCheck} for this catalog");

            return;
        }

        throw new Catfun.Controller.TcExcptionAuthenticationFailure($"not authenticated for this catalog");
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogWriteAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogWriteAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogWriteAccess(IReadOnlyCollection<Claim>? claims, Guid catalogId)
    {
        VerifyAccess(
            claims,
            catalogId,
            TCoreClaimTypes.CatalogId,
            TCoreClaimTypes.CatalogAccess,
            TCoreClaimTypes.Access_Write);
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogWriteAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogWriteAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogWriteAccess(IReadOnlyCollection<Claim>? claims, string catalogId, out Guid parsedId)
    {
        parsedId = Guid.Parse(catalogId);
        VerifyCatalogWriteAccess(claims, parsedId);
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogReadAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogReadAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogReadAccess(IReadOnlyCollection<Claim>? claims, Guid catalogId)
    {
        VerifyAccess(
            claims,
            catalogId,
            TCoreClaimTypes.CatalogId,
            TCoreClaimTypes.CatalogAccess,
            TCoreClaimTypes.Access_Read);
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogReadAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogReadAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogReadAccess(IReadOnlyCollection<Claim>? claims, string catalogId, out Guid parsedId)
    {
        parsedId = Guid.Parse(catalogId);
        VerifyCatalogReadAccess(claims, parsedId);
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogMediaWriteAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogMediaWriteAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogMediaWriteAccess(IReadOnlyCollection<Claim>? claims, Guid catalogId)
    {
        VerifyAccess(
            claims,
            catalogId,
            TCoreClaimTypes.CatalogId,
            TCoreClaimTypes.CatalogMediaAccess,
            TCoreClaimTypes.Access_Write);
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogMediaWriteAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogMediaWriteAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogMediaWriteAccess(IReadOnlyCollection<Claim>? claims, string catalogId, out Guid parsedId)
    {
        parsedId = Guid.Parse(catalogId);
        VerifyCatalogMediaWriteAccess(claims, parsedId);
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogMediaReadAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogMediaReadAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogMediaReadAccess(IReadOnlyCollection<Claim>? claims, Guid catalogId)
    {
        VerifyAccess(
            claims,
            catalogId,
            TCoreClaimTypes.CatalogId,
            TCoreClaimTypes.CatalogMediaAccess,
            TCoreClaimTypes.Access_Read);
    }

    /*----------------------------------------------------------------------------
        %%Function: VerifyCatalogMediaReadAccess
        %%Qualified: Catfun.Controller.FunctionAuthentication.Claims.VerifyCatalogMediaReadAccess
    ----------------------------------------------------------------------------*/
    public static void VerifyCatalogMediaReadAccess(IReadOnlyCollection<Claim>? claims, string catalogId, out Guid parsedId)
    {
        parsedId = Guid.Parse(catalogId);
        VerifyCatalogMediaReadAccess(claims, parsedId);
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
