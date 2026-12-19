/*----------------------------------------------------------------------------
    %%File: Auth
----------------------------------------------------------------------------*/
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Database.Shared;

/*----------------------------------------------------------------------------
    %%Class: Auth
    %%Qualified: Catfun.Database.Shared.Auth
----------------------------------------------------------------------------*/
public static class Auth
{
    /*----------------------------------------------------------------------------
        %%Function: InsertNewAuthUser
        %%Qualified: Catfun.Database.Shared.Auth.InsertNewAuthUser
    ----------------------------------------------------------------------------*/
    public static void InsertNewAuthUser(
        ISql sql,
        CorrelationID crid,
        Guid userId,
        string email,
        string passwordHash)
    {
        SqlCommandTextInit commandText = new SqlCommandTextInit(
            "INSERT INTO tc_auth (userid, email, password) VALUES (@userid, @email, @password)");

        sql.ExecuteNonQuery(
            commandText,
            cmd =>
            {
                cmd.AddParameterWithValue("@userid", userId);
                cmd.AddParameterWithValue("@email", email);
                cmd.AddParameterWithValue("@password", passwordHash);
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: GetAuthAndClaimsForEmail
        %%Qualified: Catfun.Database.Shared.Auth.GetAuthAndClaimsForEmail
    ----------------------------------------------------------------------------*/
    public static IReadOnlyCollection<(Guid UserId, string Email, string PasswordHash, string? ClaimType, string? ClaimValue)> GetAuthAndClaimsForEmail(
        ISql sql,
        CorrelationID crid,
        string email)
    {
        SqlSelect select = new SqlSelect(CatFunSql.s_SelectBase_AuthWithClaims);
        select.Where.Add("$$tc_auth$$.email = @email", SqlWhere.Op.And);

        List<(Guid UserId, string Email, string PasswordHash, string? ClaimType, string? ClaimValue)> rows =
            sql.ExecuteDelegatedQuery(
                crid,
                select.ToString(),
                (ISqlReader reader, Guid _, ref List<(Guid UserId, string Email, string PasswordHash, string? ClaimType, string? ClaimValue)> building) =>
                {
                    building.Add(
                        (
                            reader.GetGuid(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetNullableString(3),
                            reader.GetNullableString(4)
                        ));
                },
                CatFunSql.s_SelectBase_AuthWithClaims.Aliases,
                cmd => cmd.AddParameterWithValue("@email", email));

        return rows;
    }

    /*----------------------------------------------------------------------------
        %%Function: UpdatePasswordForUser
        %%Qualified: Catfun.Database.Shared.Auth.UpdatePasswordForUser
    ----------------------------------------------------------------------------*/
    public static void UpdatePasswordForUser(ISql sql, CorrelationID crid, string email, string newPasswordHash)
    {
        sql.ExecuteNonQuery(
            "UPDATE tc_auth SET password = @newPasswordHash WHERE email = @email",
            cmd =>
            {
                cmd.AddParameterWithValue("@newPasswordHash", newPasswordHash);
                cmd.AddParameterWithValue("@email", email);
            });
    }
}
