/*----------------------------------------------------------------------------
    %%File: CatSqlDatabase
----------------------------------------------------------------------------*/
using Catfun.Types.Model.Auth;
using TCore.Logging;
using TCore.SqlClient;
using TCore.SqlCore;

namespace Catfun.Database.Sql;

/*----------------------------------------------------------------------------
    %%Class: CatSqlDatabase
    %%Qualified: Catfun.Database.Sql.CatSqlDatabase
----------------------------------------------------------------------------*/
public class CatSqlDatabase : ICatDatabase
{
    private readonly string m_connectionString;

    /*----------------------------------------------------------------------------
        %%Function: CatSqlDatabase
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.CatSqlDatabase
    ----------------------------------------------------------------------------*/
    public CatSqlDatabase(string connectionString)
    {
        m_connectionString = connectionString;
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateSql
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.CreateSql
    ----------------------------------------------------------------------------*/
    public ISql CreateSql(CorrelationID correlationId)
    {
        return new LocalSqlHolder(null, correlationId, m_connectionString);
    }

    public List<AuthUserEx> GetAuthAndClaimsForEmail(CorrelationID correlationId, string email) =>
        Invoke(Catfun.Database.Shared.Auth.GetAuthAndClaimsForEmail, this, correlationId, email);

    public void UpdatePasswordForUser(CorrelationID correlationId, string email, string newPasswordHash) =>
        VoidInvoke(Catfun.Database.Shared.Auth.UpdatePasswordForUser, this, correlationId, email, newPasswordHash);

    public Guid CreateAuthUserForEmailPassword(CorrelationID correlationId, string email, string passwordHash) =>
        Invoke(Catfun.Database.Shared.Auth.CreateAuthUserForEmailPassword, this, correlationId, email, passwordHash);

    public AuthUserEx GetAuthInfoFromUser(CorrelationID correlationId, Guid userId) =>
        Invoke(Catfun.Database.Shared.Auth.GetAuthInfoFromUser, this, correlationId, userId);

    #region Generic Invoke

    /*----------------------------------------------------------------------------
        %%Function: VoidInvoke
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.VoidInvoke
    ----------------------------------------------------------------------------*/
    public delegate void VoidInvoke2Del<in T1, in T2>(ISql isql, CorrelationID correlationId, T1 t1, T2 t2);

    /*----------------------------------------------------------------------------
        %%Function: VoidInvoke
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.VoidInvoke
    ----------------------------------------------------------------------------*/
    public static void VoidInvoke<T1, T2>(
        VoidInvoke2Del<T1, T2> fun,
        CatSqlDatabase database,
        CorrelationID correlationId,
        T1 t1,
        T2 t2)
    {
        ISql? sql = null;
        try
        {
            sql = database.CreateSql(correlationId);
            fun(sql, correlationId, t1, t2);
        }
        finally
        {
            sql?.Close();
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: Invoke
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.Invoke
    ----------------------------------------------------------------------------*/
    public delegate TRet Invoke1Del<out TRet, in T1>(ISql isql, CorrelationID correlationId, T1 t1);

    /*----------------------------------------------------------------------------
        %%Function: Invoke
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.Invoke
    ----------------------------------------------------------------------------*/
    public delegate TRet Invoke2Del<out TRet, in T1, in T2>(ISql isql, CorrelationID correlationId, T1 t1, T2 t2);

    /*----------------------------------------------------------------------------
        %%Function: Invoke
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.Invoke
    ----------------------------------------------------------------------------*/
    public static TRet Invoke<TRet, T1>(
        Invoke1Del<TRet, T1> fun,
        CatSqlDatabase database,
        CorrelationID correlationId,
        T1 t1)
    {
        ISql? sql = null;
        try
        {
            sql = database.CreateSql(correlationId);
            return fun(sql, correlationId, t1);
        }
        finally
        {
            sql?.Close();
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: Invoke
        %%Qualified: Catfun.Database.Sql.CatSqlDatabase.Invoke
    ----------------------------------------------------------------------------*/
    public static TRet Invoke<TRet, T1, T2>(
        Invoke2Del<TRet, T1, T2> fun,
        CatSqlDatabase database,
        CorrelationID correlationId,
        T1 t1,
        T2 t2)
    {
        ISql? sql = null;
        try
        {
            sql = database.CreateSql(correlationId);
            return fun(sql, correlationId, t1, t2);
        }
        finally
        {
            sql?.Close();
        }
    }

    #endregion
}
