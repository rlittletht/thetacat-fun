/*----------------------------------------------------------------------------
    %%File: TcExcption
----------------------------------------------------------------------------*/
using TCore.Exceptions;

namespace Catfun.Controller;

/*----------------------------------------------------------------------------
    %%Class: TcExcption
    %%Qualified: Catfun.Controller.TcExcption
----------------------------------------------------------------------------*/
public class TcExcption : TcException
{
    /*----------------------------------------------------------------------------
        %%Function: TcExcption
        %%Qualified: Catfun.Controller.TcExcption.TcExcption
    ----------------------------------------------------------------------------*/
    public TcExcption() : base(Guid.Empty) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcption
        %%Qualified: Catfun.Controller.TcExcption.TcExcption
    ----------------------------------------------------------------------------*/
    public TcExcption(Guid crids) : base(crids) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcption
        %%Qualified: Catfun.Controller.TcExcption.TcExcption
    ----------------------------------------------------------------------------*/
    public TcExcption(string errorMessage) : base(errorMessage) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcption
        %%Qualified: Catfun.Controller.TcExcption.TcExcption
    ----------------------------------------------------------------------------*/
    public TcExcption(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcption
        %%Qualified: Catfun.Controller.TcExcption.TcExcption
    ----------------------------------------------------------------------------*/
    public TcExcption(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcption
        %%Qualified: Catfun.Controller.TcExcption.TcExcption
    ----------------------------------------------------------------------------*/
    public TcExcption(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}

/*----------------------------------------------------------------------------
    %%Class: TcExcptionAuthenticationFailure
    %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure
----------------------------------------------------------------------------*/
public class TcExcptionAuthenticationFailure : TcExcption
{
    /*----------------------------------------------------------------------------
        %%Function: TcExcptionAuthenticationFailure
        %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure.TcExcptionAuthenticationFailure
    ----------------------------------------------------------------------------*/
    public TcExcptionAuthenticationFailure() : base(Guid.Empty) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcptionAuthenticationFailure
        %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure.TcExcptionAuthenticationFailure
    ----------------------------------------------------------------------------*/
    public TcExcptionAuthenticationFailure(Guid crids) : base(crids) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcptionAuthenticationFailure
        %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure.TcExcptionAuthenticationFailure
    ----------------------------------------------------------------------------*/
    public TcExcptionAuthenticationFailure(string errorMessage) : base(errorMessage) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcptionAuthenticationFailure
        %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure.TcExcptionAuthenticationFailure
    ----------------------------------------------------------------------------*/
    public TcExcptionAuthenticationFailure(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcptionAuthenticationFailure
        %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure.TcExcptionAuthenticationFailure
    ----------------------------------------------------------------------------*/
    public TcExcptionAuthenticationFailure(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    /*----------------------------------------------------------------------------
        %%Function: TcExcptionAuthenticationFailure
        %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure.TcExcptionAuthenticationFailure
    ----------------------------------------------------------------------------*/
    public TcExcptionAuthenticationFailure(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}
