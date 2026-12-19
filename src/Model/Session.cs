/*----------------------------------------------------------------------------
    %%File: Session
----------------------------------------------------------------------------*/
using Catfun.Controller;
using Catfun.Database;

namespace Catfun.Model;

/*----------------------------------------------------------------------------
    %%Class: Session
    %%Qualified: Catfun.Model.Session
----------------------------------------------------------------------------*/
public static class Session
{
    private static ICatDatabase? m_database;

    public static ICatDatabase Database
    {
        get
        {
            if (m_database == null)
                throw new TcExcptionNotInitialized("Database has not been initialized.");

            return m_database;
        }
        set
        {
            m_database = value;
        }
    }
}
