/*----------------------------------------------------------------------------
    %%File: AuthorizeAttribute
----------------------------------------------------------------------------*/
namespace Catfun.Controller.FunctionAuthentication;

/*----------------------------------------------------------------------------
    %%Class: AuthorizeAttribute
    %%Qualified: Catfun.Controller.FunctionAuthentication.AuthorizeAttribute
----------------------------------------------------------------------------*/
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute
{
    public bool Value { get; }
    public string[]? RequiredClaims { get; set; }
    public string[]? RequiredClaimValues { get; set; }

    /*----------------------------------------------------------------------------
        %%Function: AuthorizeAttribute
        %%Qualified: Catfun.Controller.FunctionAuthentication.AuthorizeAttribute.AuthorizeAttribute
    ----------------------------------------------------------------------------*/
    public AuthorizeAttribute(bool value = true)
    {
        Value = value;
    }
}
