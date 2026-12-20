/*----------------------------------------------------------------------------
    %%File: Claims
----------------------------------------------------------------------------*/
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Database.Shared;

/*----------------------------------------------------------------------------
    %%Class: Claims
    %%Qualified: Catfun.Database.Shared.Claims
----------------------------------------------------------------------------*/
public static class Claims
{
    public static SqlCommandTextInit s_insertUserClaim =
        new SqlCommandTextInit("INSERT INTO tcat_claims (userid, claim, value) VALUES (@userid, @claim, @value)");

    public static SqlCommandTextInit s_deleteUserClaim =
        new SqlCommandTextInit("DELETE FROM tcat_claims WHERE userid=@userid AND claim=@claim");

    private static TableAliases s_aliases = new TableAliases(
        new Dictionary<string, string>
        {
            { "tcat_claims", "CLM" }
        });

    public static SqlCommandTextInit s_queryClaims = new SqlCommandTextInit(
        "SELECT $$tcat_claims$$.value FROM $$#tcat_claims$$",
        s_aliases);

    /*----------------------------------------------------------------------------
        %%Function: SetOrUpdateClaimsForUser
        %%Qualified: Catfun.Database.Shared.Claims.SetOrUpdateClaimsForUser
    ----------------------------------------------------------------------------*/
    public static void SetOrUpdateClaimsForUser(
        ISql sql,
        CorrelationID crid,
        Guid userId,
        string claimType,
        string? claims)
    {
        bool startedTransaction = false;
        try
        {
            if (!sql.InTransaction)
            {
                sql.BeginTransaction();
                startedTransaction = true;
            }

            sql.ExecuteNonQuery(
                s_deleteUserClaim,
                cmd =>
                {
                    cmd.AddParameterWithValue("@userid", userId);
                    cmd.AddParameterWithValue("@claim", claimType);
                });

            if (claims != null)
            {
                sql.ExecuteNonQuery(
                    s_insertUserClaim,
                    cmd =>
                    {
                        cmd.AddParameterWithValue("@userid", userId);
                        cmd.AddParameterWithValue("@claim", claimType);
                        cmd.AddParameterWithValue("@value", claims);
                    });
            }

            if (startedTransaction)
            {
                sql.Commit();
            }
        }
        catch
        {
            if (startedTransaction)
            {
                sql.Rollback();
            }

            throw;
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: GetClaimsForUser
        %%Qualified: Catfun.Database.Shared.Claims.GetClaimsForUser
    ----------------------------------------------------------------------------*/
    public static string? GetClaimsForUser(ISql sql, CorrelationID crid, Guid userId, string claimType)
    {
        try
        {
            SqlSelect select = new SqlSelect(s_queryClaims);
            select.Where.Add("$$tcat_claims$$.userid = @userid", SqlWhere.Op.And);
            select.Where.Add("$$tcat_claims$$.claim = @claim", SqlWhere.Op.And);

            return sql.TExecuteScalar<string>(
                select.ToCommandTextInit(),
                cmd =>
                {
                    cmd.AddParameterWithValue("@userid", userId);
                    cmd.AddParameterWithValue("@claim", claimType);
                });
        }
        catch (SqlExceptionNoResults)
        {
            return null;
        }
    }
}
