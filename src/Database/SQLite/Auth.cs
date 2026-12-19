/*----------------------------------------------------------------------------
    %%File: Auth
----------------------------------------------------------------------------*/
using Catfun.Database.Shared;
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Database.SQLite;

/*----------------------------------------------------------------------------
    %%Class: Auth
    %%Qualified: Catfun.Database.SQLite.Auth
----------------------------------------------------------------------------*/
public static class Auth
{
    public static void InsertNewAuthUser(ISql sql, CorrelationID crid, Guid userId, string email, string passwordHash) =>
        Catfun.Database.Shared.Auth.InsertNewAuthUser(sql, crid, userId, email, passwordHash);

    public static IReadOnlyCollection<(Guid UserId, string Email, string PasswordHash, string? ClaimType, string? ClaimValue)> GetAuthAndClaimsForEmail(
        ISql sql,
        CorrelationID crid,
        string email) => Catfun.Database.Shared.Auth.GetAuthAndClaimsForEmail(sql, crid, email);

    public static void UpdatePasswordForUser(ISql sql, CorrelationID crid, string email, string newPasswordHash) =>
        Catfun.Database.Shared.Auth.UpdatePasswordForUser(sql, crid, email, newPasswordHash);
}
