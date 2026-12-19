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
    private readonly bool m_value;
    private string[]? m_requiredClaims;
    private string[]? m_requiredClaimValues;

    public bool Value => m_value;
    public string[]? RequiredClaims
    {
        get { return m_requiredClaims; }
        set { m_requiredClaims = value; }
    }

    public string[]? RequiredClaimValues
    {
        get { return m_requiredClaimValues; }
        set { m_requiredClaimValues = value; }
    }

    /*----------------------------------------------------------------------------
        %%Function: AuthorizeAttribute
        %%Qualified: Catfun.Controller.FunctionAuthentication.AuthorizeAttribute.AuthorizeAttribute
    ----------------------------------------------------------------------------*/
    public AuthorizeAttribute(bool value = true)
    {
        m_value = value;
    }
}
