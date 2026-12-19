/*----------------------------------------------------------------------------
    %%File: Database
----------------------------------------------------------------------------*/
using TCore.SqlCore;

namespace Catfun.Database.SQLite;

/*----------------------------------------------------------------------------
    %%Class: Database
    %%Qualified: Catfun.Database.SQLite.Database
----------------------------------------------------------------------------*/
public class Database : ICatDatabase
{
    public static readonly Guid s_rootUserId = Guid.Parse("F46381A2-66ED-EF11-83FA-C45AB1ABAF7D");

    private readonly ISql m_connection;

    /*----------------------------------------------------------------------------
        %%Function: Database
        %%Qualified: Catfun.Database.SQLite.Database.Database

        Initialize debug-only SQLite auth/claims schema with well-known seeded credentials.
    ----------------------------------------------------------------------------*/
    public Database(string databasePath = "catfun.db")
    {
        if (!Path.Exists(databasePath))
        {
            m_connection = CreateDatabase.CreateOrInitializeDatabase(databasePath);
        }
        else
        {
            m_connection = TCore.SQLiteClient.SQLite.OpenConnection($"Data Source={databasePath}");
            CreateDatabase.ConvertDatabaseAsNeeded(m_connection);
        }
    }

    /*----------------------------------------------------------------------------
        %%Function: GetConnection
        %%Qualified: Catfun.Database.SQLite.Database.GetConnection
    ----------------------------------------------------------------------------*/
    public ISql GetConnection()
    {
        return m_connection;
    }
}
