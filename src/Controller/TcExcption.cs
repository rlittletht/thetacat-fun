using TCore.Exceptions;

namespace Catfun.Controller;

public class TcExcption : TcException
{
    public TcExcption() : base(Guid.Empty) { }
    public TcExcption(Guid crids) : base(crids) { }
    public TcExcption(string errorMessage) : base(errorMessage) { }
    public TcExcption(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    public TcExcption(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    public TcExcption(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}

public class TcExcptionAuthenticationFailure : TcExcption
{
    public TcExcptionAuthenticationFailure() : base(Guid.Empty) { }
    public TcExcptionAuthenticationFailure(Guid crids) : base(crids) { }
    public TcExcptionAuthenticationFailure(string errorMessage) : base(errorMessage) { }
    public TcExcptionAuthenticationFailure(string errorMessage, Exception innerException) : base(errorMessage, innerException) { }
    public TcExcptionAuthenticationFailure(Guid crids, string errorMessage) : base(crids, errorMessage) { }
    public TcExcptionAuthenticationFailure(Guid crids, Exception innerException, string errorMessage) : base(crids, innerException, errorMessage) { }
}
