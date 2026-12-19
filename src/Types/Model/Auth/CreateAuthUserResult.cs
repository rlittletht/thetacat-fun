/*----------------------------------------------------------------------------
    %%File: CreateAuthUserResult
----------------------------------------------------------------------------*/
namespace Catfun.Types.Model.Auth;

/*----------------------------------------------------------------------------
    %%Class: CreateAuthUserResult
    %%Qualified: Catfun.Types.Model.Auth.CreateAuthUserResult
----------------------------------------------------------------------------*/
public class CreateAuthUserResult
{
    public string UserId { get; set; } = string.Empty;

    /*----------------------------------------------------------------------------
        %%Function: ToWire
        %%Qualified: Catfun.Types.Model.Auth.CreateAuthUserResult.ToWire
    ----------------------------------------------------------------------------*/
    public Catfun.Types.Wire.Auth.CreateAuthUserResult ToWire()
    {
        return new Catfun.Types.Wire.Auth.CreateAuthUserResult
        {
            userId = UserId
        };
    }
}
