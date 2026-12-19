/*----------------------------------------------------------------------------
    %%File: FunctionContextExtensions
----------------------------------------------------------------------------*/
using Microsoft.Azure.Functions.Worker;
using System.Collections.Immutable;
using System.Reflection;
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

    /*----------------------------------------------------------------------------
        %%Function: GetTargetFunctionMethod
        %%Qualified: Catfun.Controller.Extensions.FunctionContextExtensions.GetTargetFunctionMethod
    ----------------------------------------------------------------------------*/
    public static MethodInfo? GetTargetFunctionMethod(this FunctionContext context)
    {
        string entryPoint = context.FunctionDefinition.EntryPoint;
        string assemblyPath = context.FunctionDefinition.PathToAssembly;
        Assembly assembly = Assembly.LoadFrom(assemblyPath);
        string typeName = entryPoint.Substring(0, entryPoint.LastIndexOf('.'));
        Type? type = assembly.GetType(typeName);
        string methodName = entryPoint.Substring(entryPoint.LastIndexOf('.') + 1);
        MethodInfo? method = type?.GetMethod(methodName);
        return method;
    }
}
