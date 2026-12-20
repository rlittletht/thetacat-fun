/*----------------------------------------------------------------------------
    %%File: CatDatabase
----------------------------------------------------------------------------*/

using Catfun.Database.SQLite;
using Catfun.Database.Sql;

namespace Catfun.Database;

/*----------------------------------------------------------------------------
    %%Class: CatDatabase
    %%Qualified: Catfun.Database.CatDatabase
----------------------------------------------------------------------------*/
public static class CatDatabase
{
    /*----------------------------------------------------------------------------
        %%Function: InitializeFromEnvironment
        %%Qualified: Catfun.Database.CatDatabase.InitializeFromEnvironment
    ----------------------------------------------------------------------------*/
    public static ICatDatabase InitializeFromEnvironment(string databaseSource)
    {
        if (databaseSource == "SQLite")
            return new SQLite.Database(Environment.GetEnvironmentVariable("SQLite.DatabasePath") ?? "catfun.db");

        if (databaseSource == "SqlServer.Production")
            return new CatSqlDatabase(
                Environment.GetEnvironmentVariable("Sql.Production.ConnectionString")
                ?? string.Empty);

        if (databaseSource == "SqlServer.Local")
            return new CatSqlDatabase(
                Environment.GetEnvironmentVariable("Sql.Local.ConnectionString")
                ?? string.Empty);

        throw new Exception($"Unknown database source: {databaseSource}");
    }
}
