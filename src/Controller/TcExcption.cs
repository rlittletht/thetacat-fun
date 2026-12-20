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
    public TcExcption() : base(Guid.Empty) { }
    public TcExcption(Guid crids) : base(crids) { }
    public TcExcption(string errorMessage) : base(errorMessage) { }
    public TcExcption(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    public TcExcption(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    public TcExcption(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}

/*----------------------------------------------------------------------------
    %%Class: TcExcptionAuthenticationFailure
    %%Qualified: Catfun.Controller.TcExcptionAuthenticationFailure
----------------------------------------------------------------------------*/
public class TcExcptionAuthenticationFailure : TcExcption
{
    public TcExcptionAuthenticationFailure() : base(Guid.Empty) { }
    public TcExcptionAuthenticationFailure(Guid crids) : base(crids) { }
    public TcExcptionAuthenticationFailure(string errorMessage) : base(errorMessage) { }
    public TcExcptionAuthenticationFailure(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    public TcExcptionAuthenticationFailure(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    public TcExcptionAuthenticationFailure(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}

/*----------------------------------------------------------------------------
    %%Class: TcExcptionInvalidArgument
    %%Qualified: Catfun.Controller.TcExcptionInvalidArgument
----------------------------------------------------------------------------*/
public class TcExcptionInvalidArgument : TcExcption
{
    public TcExcptionInvalidArgument() : base(Guid.Empty) { }
    public TcExcptionInvalidArgument(Guid crids) : base(crids) { }
    public TcExcptionInvalidArgument(string errorMessage) : base(errorMessage) { }
    public TcExcptionInvalidArgument(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    public TcExcptionInvalidArgument(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    public TcExcptionInvalidArgument(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}

/*----------------------------------------------------------------------------
    %%Class: TcExcptionNotInitialized
    %%Qualified: Catfun.Controller.TcExcptionNotInitialized
----------------------------------------------------------------------------*/
public class TcExcptionNotInitialized : TcExcption
{
    public TcExcptionNotInitialized() : base(Guid.Empty) { }
    public TcExcptionNotInitialized(Guid crids) : base(crids) { }
    public TcExcptionNotInitialized(string errorMessage) : base(errorMessage) { }
    public TcExcptionNotInitialized(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    public TcExcptionNotInitialized(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    public TcExcptionNotInitialized(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}
