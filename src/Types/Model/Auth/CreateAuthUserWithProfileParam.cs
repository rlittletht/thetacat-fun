/*----------------------------------------------------------------------------
    %%File: CreateAuthUserWithProfileParam
----------------------------------------------------------------------------*/
using Catfun.Controller;

namespace Catfun.Types.Model.Auth;

/*----------------------------------------------------------------------------
    %%Class: CreateAuthUserWithProfileParam
    %%Qualified: Catfun.Types.Model.Auth.CreateAuthUserWithProfileParam
----------------------------------------------------------------------------*/
public class CreateAuthUserWithProfileParam
{
    public CreateAuthUserParam AuthUser { get; set; } = new CreateAuthUserParam();
    public Catfun.Types.Model.UserProfile.UserProfile UserProfile { get; set; } = new Catfun.Types.Model.UserProfile.UserProfile();

    /*----------------------------------------------------------------------------
        %%Function: CreateFromWire
        %%Qualified: Catfun.Types.Model.Auth.CreateAuthUserWithProfileParam.CreateFromWire
    ----------------------------------------------------------------------------*/
    public static CreateAuthUserWithProfileParam CreateFromWire(Catfun.Types.Wire.Auth.CreateAuthUserWithProfileParam wire)
    {
        Guid userProfileId = Guid.Empty;

        if (!string.IsNullOrWhiteSpace(wire.UserProfile.id))
        {
            if (!Guid.TryParse(wire.UserProfile.id, out userProfileId))
            {
                throw new TcExcptionInvalidArgument("Unable to parse user profile id as a guid.");
            }
        }

        return new CreateAuthUserWithProfileParam
        {
            AuthUser = CreateAuthUserParam.CreateFromWire(wire.AuthUser),
            UserProfile = new Catfun.Types.Model.UserProfile.UserProfile
            {
                Id = userProfileId,
                FirstName = wire.UserProfile.firstName,
                LastName = wire.UserProfile.lastName
            }
        };
    }
}
