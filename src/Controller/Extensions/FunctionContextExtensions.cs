/*----------------------------------------------------------------------------
    %%File: FunctionContextExtensions
----------------------------------------------------------------------------*/
using Microsoft.Azure.Functions.Worker;
using System.Collections.Immutable;
using System.Security.Claims;

namespace Catfun.Controller.Extensions;

/*----------------------------------------------------------------------------
    %%Class: FunctionContextExtensions
    %%Qualified: Catfun.Controller.Extensions.FunctionContextExtensions
----------------------------------------------------------------------------*/
public static class FunctionContextExtensions
{
    /*----------------------------------------------------------------------------
        %%Function: Claims
        %%Qualified: Catfun.Controller.Extensions.FunctionContextExtensions.Claims
    ----------------------------------------------------------------------------*/
    public static ImmutableList<Claim>? Claims(this FunctionContext context)
    {
        if (context.Items.TryGetValue("Claims", out object? item))
            return item as ImmutableList<Claim>;

        return null;
    }
}
