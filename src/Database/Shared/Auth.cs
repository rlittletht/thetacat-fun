/*----------------------------------------------------------------------------
    %%File: Auth
----------------------------------------------------------------------------*/
using Catfun.Controller.FunctionAuthentication;
using Catfun.Types.Model.Auth;
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Database.Shared;

/*----------------------------------------------------------------------------
    %%Class: Auth
    %%Qualified: Catfun.Database.Shared.Auth
----------------------------------------------------------------------------*/
public static class Auth
{
    public static SqlCommandTextInit s_SelectBase_Auth =
        new SqlCommandTextInit("SELECT userid, email, password FROM tcat_auth");

    public static SqlCommandTextInit s_SelectBase_Claims =
        new SqlCommandTextInit("SELECT userid, claim, value FROM tcat_claims");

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
            "INSERT INTO tcat_auth (userid, email, password) VALUES (@userid, @email, @password)");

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
    public static List<AuthUserEx> GetAuthAndClaimsForEmail(
        ISql sql,
        CorrelationID crid,
        string email)
    {
        SqlSelect select = new SqlSelect(CatFunSql.s_SelectBase_AuthWithClaims);
        select.Where.Add("$$tcat_auth$$.email = @email", SqlWhere.Op.And);

        List<AuthUserEx> rows =
            sql.ExecuteDelegatedQuery(
                crid,
                select.ToString(),
                (ISqlReader reader, Guid _, ref List<AuthUserEx> building) =>
                {
                    AuthUserEx authUser = new AuthUserEx
                    {
                        UserId = reader.GetGuid(0),
                        Email = reader.GetString(1),
                        Password = reader.GetString(2),
                        DisplayName = $"{reader.GetNullableString(5)} {reader.GetNullableString(6)}",
                        Claim = reader.GetNullableString(3),
                        ClaimValue = reader.GetNullableString(4)
                    };
                    building.Add(authUser);
                },
                CatFunSql.s_SelectBase_AuthWithClaims.Aliases,
                cmd => cmd.AddParameterWithValue("@email", email));

        return rows;
    }

    /*----------------------------------------------------------------------------
        %%Function: GetAuthInfoFromUser
        %%Qualified: Catfun.Database.Shared.Auth.GetAuthInfoFromUser
    ----------------------------------------------------------------------------*/
    public static AuthUserEx GetAuthInfoFromUser(ISql sql, CorrelationID crid, Guid userId)
    {
        SqlSelect select = new SqlSelect(CatFunSql.s_SelectBase_AuthWithClaims);
        select.Where.Add("$$tcat_auth$$.userid = @userId", SqlWhere.Op.And);

        AuthUserEx authUser = sql.ExecuteDelegatedQuery<AuthUserEx>(
            crid,
            select.ToString(),
            (ISqlReader reader, Guid _, ref AuthUserEx building) =>
            {
                building.UserId = reader.GetGuid(0);
                building.Email = reader.GetString(1);
                building.Password = reader.GetString(2);
                building.DisplayName = $"{reader.GetNullableString(5)} {reader.GetNullableString(6)}";
                building.Claim = reader.GetNullableString(3);
                building.ClaimValue = reader.GetNullableString(4);
            },
            CatFunSql.s_SelectBase_AuthWithClaims.Aliases,
            cmd => cmd.AddParameterWithValue("@userId", userId));

        return authUser;
    }

    /*----------------------------------------------------------------------------
        %%Function: UpdatePasswordForUser
        %%Qualified: Catfun.Database.Shared.Auth.UpdatePasswordForUser
    ----------------------------------------------------------------------------*/
    public static void UpdatePasswordForUser(ISql sql, CorrelationID crid, string email, string newPasswordHash)
    {
        sql.ExecuteNonQuery(
            "UPDATE tcat_auth SET password = @newPasswordHash WHERE email = @email",
            cmd =>
            {
                cmd.AddParameterWithValue("@newPasswordHash", newPasswordHash);
                cmd.AddParameterWithValue("@email", email);
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateAuthUserForEmailPassword
        %%Qualified: Catfun.Database.Shared.Auth.CreateAuthUserForEmailPassword
    ----------------------------------------------------------------------------*/
    public static Guid CreateAuthUserForEmailPassword(ISql sql, CorrelationID crid, string email, string passwordHash)
    {
        Guid userId = RT.Comb.Provider.Sql.Create();

        sql.BeginTransaction();
        try
        {
            InsertNewAuthUser(sql, crid, userId, email, passwordHash);
            Claims.SetOrUpdateClaimsForUser(
                sql,
                crid,
                userId,
                TCoreClaimTypes.AssetAccess,
                string.Join(",", [TCoreClaimTypes.Access_Write, TCoreClaimTypes.Access_Read]));
            Claims.SetOrUpdateClaimsForUser(
                sql,
                crid,
                userId,
                TCoreClaimTypes.UserProfile,
                string.Join(",", [TCoreClaimTypes.Access_Write, TCoreClaimTypes.Access_Read]));
        }
        catch
        {
            sql.Rollback();
            throw;
        }

        sql.Commit();
        return userId;
    }
}
