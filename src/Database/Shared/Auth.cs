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
    public static List<AuthUserEx> GetAuthAndClaimsForEmailOrUserIdAndCatalog(
        ISql sql,
        CorrelationID crid,
        string? email,
        Guid? userId,
        Guid? catalogId)
    {
        if (userId == null && email == null)
            throw new ArgumentException("Either email or userId must be provided.");
        
        SqlSelect select = new SqlSelect(CatFunSql.s_SelectBase_AuthWithClaims);
        select.Where.StartGroup(SqlWhere.Op.And);
        if (catalogId != null)
        {
            // be careful to match against usergroupsmap -- this will make sure the user
            // is associated with this catalogid
            select.Where.StartGroup(SqlWhere.Op.And);
            select.Where.Add("$$tcat_usercatalogmap$$.catalogid IS NOT NULL", SqlWhere.Op.And);
            select.Where.Add("$$tcat_usercatalogmap$$.catalogid = @catalogId", SqlWhere.Op.And);
            select.Where.EndGroup();
        }
        else
        {
            select.Where.Add("$$tcat_usercatalogmap$$.catalogid IS NOT NULL", SqlWhere.Op.And);
        }
        select.Where.Add("$$tcat_claims$$.catalogid = @rootCatalogId", SqlWhere.Op.Or);
        select.Where.EndGroup();
        
        if (email != null)
            select.Where.Add("$$tcat_auth$$.email = @email", SqlWhere.Op.And);
        if (userId != null)
            select.Where.Add("$$tcat_auth$$.userid = @userId", SqlWhere.Op.And);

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
                        ClaimValue = reader.GetNullableString(4),
                        CatalogId = reader.GetNullableGuid(7),
                        CatalogName = reader.GetNullableString(8),
                        CatalogDescription = reader.GetNullableString(9)
                    };
                    building.Add(authUser);
                },
                CatFunSql.s_SelectBase_AuthWithClaims.Aliases,
                cmd =>
                {
                    if (email != null)
                        cmd.AddParameterWithValue("@email", email);
                    if (userId != null)
                        cmd.AddParameterWithValue("@userId", userId);
                    
                    if (catalogId != null)
                        cmd.AddParameterWithValue("@catalogId", catalogId);
                    
                    cmd.AddParameterWithValue("@rootCatalogId", TCoreClaimTypes.s_rootCatalogId);
                });

        return rows;
    }

    public static List<AuthUserEx> GetAuthAndClaimsForEmailAndCatalog(
        ISql sql,
        CorrelationID crid,
        string email,
        Guid? catalogId)
    {
        return GetAuthAndClaimsForEmailOrUserIdAndCatalog(sql, crid, email, null, catalogId);
    }
    
    /*----------------------------------------------------------------------------
        %%Function: GetAuthInfoFromUser
        %%Qualified: Catfun.Database.Shared.Auth.GetAuthInfoFromUser
    ----------------------------------------------------------------------------*/
    public static List<AuthUserEx> GetAuthInfoFromUserAndCatalog(ISql sql, CorrelationID crid, Guid userId, Guid? catalogId)
    {
        return GetAuthAndClaimsForEmailOrUserIdAndCatalog(sql, crid, null, userId, catalogId);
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
