using Microsoft.Azure.Functions.Worker;
using System.Collections.Immutable;
using System.Security.Claims;

namespace Catfun.Controller.Extensions;

public static class FunctionContextExtensions
{
    public static ImmutableList<Claim>? Claims(this FunctionContext context)
    {
        if (context.Items.TryGetValue("Claims", out object? item))
            return item as ImmutableList<Claim>;

        return null;
    }
}
