/*----------------------------------------------------------------------------
    %%File: CreateAuthUserParam
----------------------------------------------------------------------------*/
namespace Catfun.Types.Wire.Auth;

/*----------------------------------------------------------------------------
    %%Class: CreateAuthUserParam
    %%Qualified: Catfun.Types.Wire.Auth.CreateAuthUserParam
----------------------------------------------------------------------------*/
public class CreateAuthUserParam
{
    public string email { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
}
