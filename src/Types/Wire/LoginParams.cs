/*----------------------------------------------------------------------------
    %%File: LoginParams
----------------------------------------------------------------------------*/
namespace Catfun.Types.Wire;

/*----------------------------------------------------------------------------
    %%Class: LoginParams
    %%Qualified: Catfun.Types.Wire.LoginParams
----------------------------------------------------------------------------*/
public class LoginParams
{
    public string email { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
    public string? catalogId { get; set; }
}
