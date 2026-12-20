/*----------------------------------------------------------------------------
    %%File: Database
----------------------------------------------------------------------------*/
using Catfun.Types.Model.Auth;
using TCore.SqlCore;

namespace Catfun.Database.SQLite;

/*----------------------------------------------------------------------------
    %%Class: Database
    %%Qualified: Catfun.Database.SQLite.Database
----------------------------------------------------------------------------*/
public class Database : ICatDatabase
{
    // this is the local debugging default userid
    public static readonly Guid s_rootUserId = Guid.Parse("00000001-0001-0001-0001-000000000001");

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

    /*----------------------------------------------------------------------------
        %%Function: GetAuthInfoFromUser
        %%Qualified: Catfun.Database.SQLite.Database.GetAuthInfoFromUser
    ----------------------------------------------------------------------------*/
    public AuthUserEx GetAuthInfoFromUser(TCore.Logging.CorrelationID correlationId, Guid userId)
    {
        return Catfun.Database.Shared.Auth.GetAuthInfoFromUser(m_connection, correlationId, userId);
    }

    /*----------------------------------------------------------------------------
        %%Function: GetAuthAndClaimsForEmail
        %%Qualified: Catfun.Database.SQLite.Database.GetAuthAndClaimsForEmail
    ----------------------------------------------------------------------------*/
    public List<AuthUserEx> GetAuthAndClaimsForEmail(TCore.Logging.CorrelationID correlationId, string email)
    {
        return Catfun.Database.Shared.Auth.GetAuthAndClaimsForEmail(m_connection, correlationId, email);
    }

    /*----------------------------------------------------------------------------
        %%Function: UpdatePasswordForUser
        %%Qualified: Catfun.Database.SQLite.Database.UpdatePasswordForUser
    ----------------------------------------------------------------------------*/
    public void UpdatePasswordForUser(TCore.Logging.CorrelationID correlationId, string email, string newPasswordHash)
    {
        Catfun.Database.Shared.Auth.UpdatePasswordForUser(m_connection, correlationId, email, newPasswordHash);
    }

    /*----------------------------------------------------------------------------
        %%Function: CreateAuthUserForEmailPassword
        %%Qualified: Catfun.Database.SQLite.Database.CreateAuthUserForEmailPassword
    ----------------------------------------------------------------------------*/
    public Guid CreateAuthUserForEmailPassword(TCore.Logging.CorrelationID correlationId, string email, string passwordHash)
    {
        return Catfun.Database.Shared.Auth.CreateAuthUserForEmailPassword(m_connection, correlationId, email, passwordHash);
    }

    /*----------------------------------------------------------------------------
        %%Function: SetUserProfile
        %%Qualified: Catfun.Database.SQLite.Database.SetUserProfile
    ----------------------------------------------------------------------------*/
    public void SetUserProfile(TCore.Logging.CorrelationID correlationId, Guid userId, string firstName, string lastName)
    {
        Catfun.Database.Shared.UserProfile.SetUserProfile(m_connection, correlationId, userId, firstName, lastName);
    }
}
