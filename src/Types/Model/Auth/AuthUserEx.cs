/*----------------------------------------------------------------------------
    %%File: AuthUserEx
----------------------------------------------------------------------------*/
namespace Catfun.Types.Model.Auth;

/*----------------------------------------------------------------------------
    %%Class: AuthUserEx
    %%Qualified: Catfun.Types.Model.Auth.AuthUserEx
----------------------------------------------------------------------------*/
public class AuthUserEx
{
    public Guid UserId { get; set; } = Guid.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Claim { get; set; }
    public string? ClaimValue { get; set; }
}
