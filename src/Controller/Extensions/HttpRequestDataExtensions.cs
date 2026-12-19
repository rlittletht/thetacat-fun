/*----------------------------------------------------------------------------
    %%File: HttpRequestDataExtensions
----------------------------------------------------------------------------*/
using Microsoft.Azure.Functions.Worker.Http;

namespace Catfun.Controller.Extensions;

/*----------------------------------------------------------------------------
    %%Class: HttpRequestDataExtensions
    %%Qualified: Catfun.Controller.Extensions.HttpRequestDataExtensions
----------------------------------------------------------------------------*/
public static class HttpRequestDataExtensions
{
    /*----------------------------------------------------------------------------
        %%Function: Origin
        %%Qualified: Catfun.Controller.Extensions.HttpRequestDataExtensions.Origin
    ----------------------------------------------------------------------------*/
    public static string? Origin(this HttpRequestData request)
    {
        return request.Headers
            .FirstOrDefault(h => h.Key.Equals("Origin", StringComparison.InvariantCultureIgnoreCase))
            .Value?.FirstOrDefault();
    }
}
