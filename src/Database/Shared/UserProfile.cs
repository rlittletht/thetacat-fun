/*----------------------------------------------------------------------------
    %%File: UserProfile
----------------------------------------------------------------------------*/
using TCore.Logging;
using TCore.SqlCore;

namespace Catfun.Database.Shared;

/*----------------------------------------------------------------------------
    %%Class: UserProfile
    %%Qualified: Catfun.Database.Shared.UserProfile
----------------------------------------------------------------------------*/
public static class UserProfile
{
    /*----------------------------------------------------------------------------
        %%Function: SetUserProfile
        %%Qualified: Catfun.Database.Shared.UserProfile.SetUserProfile
    ----------------------------------------------------------------------------*/
    public static void SetUserProfile(
        ISql sql,
        CorrelationID crid,
        Guid userId,
        string firstName,
        string lastName)
    {
        sql.ExecuteNonQuery(
            "DELETE FROM tcat_userprofile WHERE id = @id",
            cmd =>
            {
                cmd.AddParameterWithValue("@id", userId);
            });

        sql.ExecuteNonQuery(
            "INSERT INTO tcat_userprofile (id, firstname, lastname) VALUES (@id, @firstname, @lastname)",
            cmd =>
            {
                cmd.AddParameterWithValue("@id", userId);
                cmd.AddParameterWithValue("@firstname", firstName);
                cmd.AddParameterWithValue("@lastname", lastName);
            });
    }
}
