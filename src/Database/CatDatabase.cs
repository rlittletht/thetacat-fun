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
            return new CatSQLiteDatabase();

        if (databaseSource == "SqlServer")
            return new CatSqlDatabase();

        throw new Exception($"Unknown database source: {databaseSource}");
    }
}
