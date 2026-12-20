/*----------------------------------------------------------------------------
    %%File: ICatDatabase
----------------------------------------------------------------------------*/
namespace Catfun.Database;

/*----------------------------------------------------------------------------
    %%Class: ICatDatabase
    %%Qualified: Catfun.Database.ICatDatabase
----------------------------------------------------------------------------*/
public interface ICatDatabase
{
    public Catfun.Types.Model.Auth.AuthUserEx GetAuthInfoFromUser(TCore.Logging.CorrelationID correlationId, Guid userId);
    public List<Catfun.Types.Model.Auth.AuthUserEx> GetAuthAndClaimsForEmail(TCore.Logging.CorrelationID correlationId, string email);
    public void UpdatePasswordForUser(TCore.Logging.CorrelationID correlationId, string email, string newPasswordHash);
    public Guid CreateAuthUserForEmailPassword(TCore.Logging.CorrelationID correlationId, string email, string passwordHash);
    public void SetUserProfile(TCore.Logging.CorrelationID correlationId, Guid userId, string firstName, string lastName);
}
