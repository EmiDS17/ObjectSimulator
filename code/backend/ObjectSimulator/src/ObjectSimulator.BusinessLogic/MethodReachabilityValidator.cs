using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class MethodReachabilityValidator : IMethodReachabilityValidator
{
    private readonly IAttributeRepository _attributeRepository;

    public MethodReachabilityValidator(IAttributeRepository attributeRepository)
    {
        _attributeRepository = attributeRepository;
    }

    public bool IsReachable(Class fromClass, Method fromMethod, Method targetMethod)
    {
        if(fromMethod.Id == targetMethod.Id)
        {
            return true;
        }

        if(IsPublic(targetMethod) && targetMethod.IsStatic)
        {
            return true;
        }

        if(fromClass.Methods.Contains(targetMethod))
        {
            return true;
        }

        if(IsPublicOrProtected(targetMethod) && IsInHierarchy(fromClass, targetMethod))
        {
            return true;
        }

        if(!IsPublic(targetMethod))
        {
            return false;
        }

        return IsFromParameter(fromMethod, targetMethod) ||
               IsFromLocalVariable(fromMethod, targetMethod) ||
               IsFromAttribute(fromClass, targetMethod) ||
               IsFromStaticAttribute(targetMethod);
    }

    private static bool IsPublic(Method targetMethod) => targetMethod.AccessType.Name.Equals("public");
    private static bool IsProtected(Method targetMethod) => targetMethod.AccessType.Name.Equals("protected");
    private static bool IsPublicOrProtected(Method targetMethod) => IsPublic(targetMethod) || IsProtected(targetMethod);

    private static bool IsInHierarchy(Class fromClass, Method targetMethod)
    {
        return fromClass.GetPublicOrProtectedMethods().Contains(targetMethod);
    }

    private static bool IsFromAttribute(Class fromClass, Method targetMethod)
    {
        return fromClass.Attributes.Any(attr => attr.ReferenceType.GetPublicMethods().Contains(targetMethod));
    }

    private static bool IsFromParameter(Method fromMethod, Method targetMethod)
    {
        return fromMethod.Parameters.Any(param => param.SimulatedType.GetPublicMethods().Contains(targetMethod));
    }

    private static bool IsFromLocalVariable(Method fromMethod, Method targetMethod)
    {
        return fromMethod.LocalVariables.Any(lv => lv.ReferenceType.GetPublicMethods().Contains(targetMethod));
    }

    private bool IsFromStaticAttribute(Method targetMethod)
    {
        var publicStaticAttributes = _attributeRepository.GetAllPublicStaticAttributes();
        return publicStaticAttributes.Any(attr => attr.ReferenceType.GetPublicMethods().Contains(targetMethod));
    }
}
