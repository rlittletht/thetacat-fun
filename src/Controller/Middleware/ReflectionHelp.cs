/*----------------------------------------------------------------------------
    %%File: ReflectionHelp
----------------------------------------------------------------------------*/
using Catfun.Controller.Extensions;
using Microsoft.Azure.Functions.Worker;
using System.Reflection;

namespace Catfun.Controller.Middleware;

/*----------------------------------------------------------------------------
    %%Class: ReflectionHelp
    %%Qualified: Catfun.Controller.Middleware.ReflectionHelp
----------------------------------------------------------------------------*/
public static class ReflectionHelp
{
    /*----------------------------------------------------------------------------
        %%Function: GetCustomAttributesOnClassAndMethod
        %%Qualified: Catfun.Controller.Middleware.ReflectionHelp.GetCustomAttributesOnClassAndMethod
    ----------------------------------------------------------------------------*/
    public static List<T> GetCustomAttributesOnClassAndMethod<T>(MethodInfo targetMethod) where T : Attribute
    {
        IEnumerable<T> methodAttributes = targetMethod.GetCustomAttributes<T>();
        IEnumerable<T>? classAttributes = targetMethod.DeclaringType?.GetCustomAttributes<T>();

        if (classAttributes != null)
            return methodAttributes.Concat(classAttributes).ToList();

        return methodAttributes.ToList();
    }

    /*----------------------------------------------------------------------------
        %%Function: GetCustomAttributesOnClassAndMethod
        %%Qualified: Catfun.Controller.Middleware.ReflectionHelp.GetCustomAttributesOnClassAndMethod
    ----------------------------------------------------------------------------*/
    public static List<T> GetCustomAttributesOnClassAndMethod<T>(FunctionContext context) where T : Attribute
    {
        MethodInfo? targetMethod = context.GetTargetFunctionMethod();
        if (targetMethod == null)
            return new List<T>();

        return GetCustomAttributesOnClassAndMethod<T>(targetMethod);
    }

    /*----------------------------------------------------------------------------
        %%Function: GetCustomAttributesOnParameters
        %%Qualified: Catfun.Controller.Middleware.ReflectionHelp.GetCustomAttributesOnParameters
    ----------------------------------------------------------------------------*/
    public static List<T> GetCustomAttributesOnParameters<T>(MethodInfo targetMethod) where T : Attribute
    {
        List<T> allAttributes = new List<T>();
        foreach (ParameterInfo parameterInfo in targetMethod.GetParameters())
        {
            IEnumerable<T> attributes = parameterInfo.GetCustomAttributes<T>();
            allAttributes.AddRange(attributes);
        }

        return allAttributes;
    }

    /*----------------------------------------------------------------------------
        %%Function: GetCustomAttributesOnParameters
        %%Qualified: Catfun.Controller.Middleware.ReflectionHelp.GetCustomAttributesOnParameters
    ----------------------------------------------------------------------------*/
    public static List<T> GetCustomAttributesOnParameters<T>(FunctionContext context) where T : Attribute
    {
        MethodInfo? targetMethod = context.GetTargetFunctionMethod();
        if (targetMethod == null)
            return new List<T>();

        return GetCustomAttributesOnParameters<T>(targetMethod);
    }
}
