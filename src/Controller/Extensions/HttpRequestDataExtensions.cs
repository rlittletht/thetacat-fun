using Microsoft.Azure.Functions.Worker.Http;

namespace Catfun.Controller.Extensions;

public static class HttpRequestDataExtensions
{
    public static string? Origin(this HttpRequestData request)
    {
        return request.Headers
            .FirstOrDefault(h => h.Key.Equals("Origin", StringComparison.InvariantCultureIgnoreCase))
            .Value?.FirstOrDefault();
    }
}
