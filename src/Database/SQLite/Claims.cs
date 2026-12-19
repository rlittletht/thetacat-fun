/*----------------------------------------------------------------------------
    %%File: Claims
----------------------------------------------------------------------------*/
using Catfun.Database.Shared;
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Database.SQLite;

/*----------------------------------------------------------------------------
    %%Class: Claims
    %%Qualified: Catfun.Database.SQLite.Claims
----------------------------------------------------------------------------*/
public static class Claims
{
    public static void SetOrUpdateClaimsForUser(ISql sql, CorrelationID crid, Guid userId, string claimType, string? claims) =>
        Catfun.Database.Shared.Claims.SetOrUpdateClaimsForUser(sql, crid, userId, claimType, claims);

    public static string? GetClaimsForUser(ISql sql, CorrelationID crid, Guid userId, string claimType) =>
        Catfun.Database.Shared.Claims.GetClaimsForUser(sql, crid, userId, claimType);
}
