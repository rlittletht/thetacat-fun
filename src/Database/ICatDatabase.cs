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
    public List<Catfun.Types.Model.Auth.AuthUserEx> GetAuthInfoFromUserAndCatalog(TCore.Logging.CorrelationID correlationId, Guid userId, Guid? catalogId);
    public List<Catfun.Types.Model.Auth.AuthUserEx> GetAuthAndClaimsForEmailAndCatalog(TCore.Logging.CorrelationID correlationId, string email, Guid? catalogId);
    public void UpdatePasswordForUser(TCore.Logging.CorrelationID correlationId, string email, string newPasswordHash);
    public Guid CreateAuthUserForEmailPassword(TCore.Logging.CorrelationID correlationId, string email, string passwordHash);
    public void SetUserProfile(TCore.Logging.CorrelationID correlationId, Guid userId, string firstName, string lastName);
}
