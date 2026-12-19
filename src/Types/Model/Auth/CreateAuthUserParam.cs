/*----------------------------------------------------------------------------
    %%File: CreateAuthUserParam
----------------------------------------------------------------------------*/
namespace Catfun.Types.Model.Auth;

/*----------------------------------------------------------------------------
    %%Class: CreateAuthUserParam
    %%Qualified: Catfun.Types.Model.Auth.CreateAuthUserParam
----------------------------------------------------------------------------*/
public class CreateAuthUserParam
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    /*----------------------------------------------------------------------------
        %%Function: CreateFromWire
        %%Qualified: Catfun.Types.Model.Auth.CreateAuthUserParam.CreateFromWire
    ----------------------------------------------------------------------------*/
    public static CreateAuthUserParam CreateFromWire(Catfun.Types.Wire.Auth.CreateAuthUserParam wire)
    {
        return new CreateAuthUserParam
        {
            Email = wire.email,
            Password = wire.password
        };
    }
}
