/*----------------------------------------------------------------------------
    %%File: CreateDatabase
----------------------------------------------------------------------------*/
using Catfun.Controller.FunctionAuthentication;
using TCore.SQLiteClient;
using TCore.SqlCore;

namespace Catfun.Database.SQLite;

/*----------------------------------------------------------------------------
    %%Class: CreateDatabase
    %%Qualified: Catfun.Database.SQLite.CreateDatabase
----------------------------------------------------------------------------*/
public static class CreateDatabase
{
    public const string DebugRootEmail = "debug@catfun.local";
    public const string DebugRootPasswordHash = "$2a$11$LcsP0vNs02sdfwKcIYj7FuKM7BRlB61zxKfzjFxrAhFbNgNZcIeLO";

    /*----------------------------------------------------------------------------
        %%Function: CreateAuthTable
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.CreateAuthTable

        Create auth table for local debugging only and seed a well-known debug password.
    ----------------------------------------------------------------------------*/
    private static void CreateAuthTable(ISql connection)
    {
        connection.ExecuteNonQuery(
            "CREATE TABLE IF NOT EXISTS tcat_auth ("
            + "email NVARCHAR(128) NOT NULL PRIMARY KEY,"
            + "password NVARCHAR(128) NOT NULL,"
            + "userid VARCHAR(36) NOT NULL);");

        SqlCommandTextInit insertAuth = new SqlCommandTextInit(
            "INSERT OR IGNORE INTO tcat_auth (email, password, userid) VALUES (@email, @password, @userid)");

        connection.ExecuteNonQuery(
            insertAuth,
            cmd =>
            {
                cmd.AddParameterWithValue("@email", DebugRootEmail);
                cmd.AddParameterWithValue("@password", DebugRootPasswordHash);
                cmd.AddParameterWithValue("@userid", Database.s_rootUserId);
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateClaimsTable
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.CreateClaimsTable

        Create claims table for local debugging only and seed broad debug claims.
    ----------------------------------------------------------------------------*/
    private static void CreateClaimsTable(ISql connection)
    {
        connection.ExecuteNonQuery(
            "CREATE TABLE IF NOT EXISTS tcat_claims ("
            + "userid VARCHAR(36) NOT NULL,"
            + "catalogid VARCHAR(36) NOT NULL,"
            + "claim NVARCHAR(128) NOT NULL,"
            + "value NVARCHAR(512) NULL,"
            + "PRIMARY KEY('userid','claim'));");

        SqlCommandTextInit insertClaim = new SqlCommandTextInit(
            "INSERT OR IGNORE INTO tcat_claims (userid, catalogid, claim, value) VALUES (@userid, @catalogid, @claim, @value)");

        connection.ExecuteNonQuery(
            insertClaim,
            cmd =>
            {
                cmd.AddParameterWithValue("@userid", Database.s_rootUserId);
                cmd.AddParameterWithValue("@catalogid", TCoreClaimTypes.s_rootCatalogId);
                cmd.AddParameterWithValue("@claim", TCoreClaimTypes.ResetPassword);
                cmd.AddParameterWithValue(
                    "@value",
                    string.Join(",", [TCoreClaimTypes.Access_Read, TCoreClaimTypes.Access_Write, TCoreClaimTypes.Access_Create]));
            });

        connection.ExecuteNonQuery(
            insertClaim,
            cmd =>
            {
                cmd.AddParameterWithValue("@userid", Database.s_rootUserId);
                cmd.AddParameterWithValue("@catalogid", TCoreClaimTypes.s_rootCatalogId);
                cmd.AddParameterWithValue("@claim", TCoreClaimTypes.DatabaseRepair);
                cmd.AddParameterWithValue(
                    "@value",
                    string.Join(",", [TCoreClaimTypes.Access_Read, TCoreClaimTypes.Access_Write, TCoreClaimTypes.Access_Create]));
            });

        connection.ExecuteNonQuery(
            insertClaim,
            cmd =>
            {
                cmd.AddParameterWithValue("@userid", Database.s_rootUserId);
                cmd.AddParameterWithValue("@catalogid", TCoreClaimTypes.s_rootCatalogId);
                cmd.AddParameterWithValue("@claim", TCoreClaimTypes.UserProfile);
                cmd.AddParameterWithValue(
                    "@value",
                    string.Join(",", [TCoreClaimTypes.Access_Read, TCoreClaimTypes.Access_Write, TCoreClaimTypes.Access_Create]));
            });
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateUserProfileTable
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.CreateUserProfileTable
    ----------------------------------------------------------------------------*/
    private static void CreateUserProfileTable(ISql connection)
    {
        connection.ExecuteNonQuery(
            "CREATE TABLE IF NOT EXISTS tcat_userprofile ("
            + "id VARCHAR(36) NOT NULL PRIMARY KEY,"
            + "firstname VARCHAR(64) NOT NULL,"
            + "lastname VARCHAR(64) NOT NULL);");
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateUserCatalogMapTable
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.CreateUserCatalogMapTable
    ----------------------------------------------------------------------------*/
    private static void CreateUserCatalogMapTable(ISql connection)
    {
        connection.ExecuteNonQuery(
            "CREATE TABLE IF NOT EXISTS tcat_usercatalogmap ("
            + "userid VARCHAR(36) NOT NULL,"
            + "catalogid VARCHAR(36) NOT NULL,"
            + "PRIMARY KEY('userid','catalogid'));");
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateCatalogsTable
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.CreateCatalogsTable
    ----------------------------------------------------------------------------*/
    private static void CreateCatalogsTable(ISql connection)
    {
        connection.ExecuteNonQuery(
            "CREATE TABLE IF NOT EXISTS tcat_catalogs ("
            + "id VARCHAR(36) NOT NULL PRIMARY KEY,"
            + "name NVARCHAR(50) NOT NULL,"
            + "description NVARCHAR(256) NOT NULL);");
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateOrInitializeDatabase
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.CreateOrInitializeDatabase

        Initialize local SQLite auth/claims schema for debugging. Do not use in production.
    ----------------------------------------------------------------------------*/
    public static ISql CreateOrInitializeDatabase(string databasePath)
    {
        TCore.SQLiteClient.SQLite connection = TCore.SQLiteClient.SQLite.OpenConnection($"Data Source={databasePath}");
        CreateAuthTable(connection);
        CreateClaimsTable(connection);
        CreateUserProfileTable(connection);
        CreateUserCatalogMapTable(connection);
        CreateCatalogsTable(connection);
        return connection;
    }

    /*----------------------------------------------------------------------------
        %%Function: IsTableDefined
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.IsTableDefined
    ----------------------------------------------------------------------------*/
    private static bool IsTableDefined(ISql connection, string tableName)
    {
        SqlCommandTextInit commandText = new SqlCommandTextInit(
            "SELECT name FROM sqlite_master WHERE type='table' AND name=@tableName");

        try
        {
            string value = connection.TExecuteScalar<string>(
                commandText,
                cmd => cmd.AddParameterWithValue("@tableName", tableName));

            return !string.IsNullOrWhiteSpace(value);
        }
        catch (SqlExceptionNoResults)
        {
            return false;
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: ConvertDatabaseAsNeeded
        %%Qualified: Catfun.Database.SQLite.CreateDatabase.ConvertDatabaseAsNeeded

        Ensure required debug-only SQLite auth and claims tables exist for existing local databases.
    ----------------------------------------------------------------------------*/
    public static void ConvertDatabaseAsNeeded(ISql connection)
    {
        if (!IsTableDefined(connection, "tcat_auth"))
        {
            CreateAuthTable(connection);
        }

        if (!IsTableDefined(connection, "tcat_claims"))
        {
            CreateClaimsTable(connection);
        }

        if (!IsTableDefined(connection, "tcat_userprofile"))
        {
            CreateUserProfileTable(connection);
        }

        if (!IsTableDefined(connection, "tcat_usercatalogmap"))
        {
            CreateUserCatalogMapTable(connection);
        }

        if (!IsTableDefined(connection, "tcat_catalogs"))
        {
            CreateCatalogsTable(connection);
        }
    }
}
