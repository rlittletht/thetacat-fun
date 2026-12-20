/*----------------------------------------------------------------------------
    %%File: CreateAuthUserWithProfileParam
----------------------------------------------------------------------------*/
namespace Catfun.Types.Wire.Auth;

/*----------------------------------------------------------------------------
    %%Class: CreateAuthUserWithProfileParam
    %%Qualified: Catfun.Types.Wire.Auth.CreateAuthUserWithProfileParam
----------------------------------------------------------------------------*/
public class CreateAuthUserWithProfileParam
{
    public CreateAuthUserParam AuthUser { get; set; } = new CreateAuthUserParam();
    public Catfun.Types.Wire.UserProfile.UserProfile UserProfile { get; set; } = new Catfun.Types.Wire.UserProfile.UserProfile();
}
