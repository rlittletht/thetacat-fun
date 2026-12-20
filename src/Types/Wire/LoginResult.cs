/*----------------------------------------------------------------------------
    %%File: LoginResult
----------------------------------------------------------------------------*/
namespace Catfun.Types.Wire;

/*----------------------------------------------------------------------------
    %%Class: LoginResult
    %%Qualified: Catfun.Types.Wire.LoginResult
----------------------------------------------------------------------------*/
public class LoginResult : UiVisibility
{
    public string email { get; set; } = string.Empty;
    public string displayName { get; set; } = string.Empty;
    public string userId { get; set; } = string.Empty;
}
