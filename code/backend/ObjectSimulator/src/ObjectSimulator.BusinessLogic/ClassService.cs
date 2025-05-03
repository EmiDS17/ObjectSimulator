using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.BusinessLogic;

public class ClassService(IClassRepository classRepository, IMethodRepository methodRepository) : IClassService
{
    public void RemoveMethod(int classId, int methodId)
    {
        Class classEntity = GetClass(classId);

        Method methodEntity = GetMethod(methodId);

        ValidateMethodUsage(methodId);

        RemoveMethodFromClass(classEntity, methodEntity);

        classRepository.Update(classEntity);
    }

    public void AddInnerMethodCall(int classId, int methodId, AddInnerMethodCallArgs args)
         {
             var classEntity = GetClass(classId);
     
             var methodEntity = GetMethod(methodId);
     
             CheckMethodBelongsToClass(classEntity, methodEntity);
     
             var innerMethodToAdd = GetMethod(args.InnerMethodId, "Inner method not found.");
     
             if(!IsReachableMethod(classEntity, methodEntity, innerMethodToAdd))
             {
                 throw new InvalidOperationException("This method call is not reachable from the current method.");
             }
     
             methodEntity.AddInnerMethod(args.CallerName, innerMethodToAdd);
             methodRepository.Update(methodEntity);
         }
     
         #region Auxiliary Methods
     
         private static bool IsReachableMethod(Class fromClass, Method fromMethod, Method targetMethod)
         {
             if(fromMethod.Id == targetMethod.Id)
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
     
             if(IsFromAttribute(fromClass, targetMethod))
             {
                 return true;
             }
     
             if(IsFromParameter(fromMethod, targetMethod))
             {
                 return true;
             }
     
             if(IsFromLocalVariable(fromMethod, targetMethod))
             {
                 return true;
             }
     
             return false;
         }

    private static bool IsFromLocalVariable(Method fromMethod, Method targetMethod)
    {
        return fromMethod.LocalVariables.Any(lv => lv.SimulatedType.GetPublicOrProtectedMethods().Contains(targetMethod));
    }

    private static bool IsFromParameter(Method fromMethod, Method targetMethod)
    {
        return fromMethod.Parameters.Any(param => param.SimulatedType.GetPublicOrProtectedMethods().Contains(targetMethod));
    }

    private static bool IsFromAttribute(Class fromClass, Method targetMethod)
    {
        return fromClass.Attributes.Any(attr => attr.SimulatedType.GetPublicOrProtectedMethods().Contains(targetMethod));
    }

    private static bool IsPublic(Method targetMethod) => targetMethod.AccessType.Name.Equals("public");
    private static bool IsProtected(Method targetMethod) => targetMethod.AccessType.Name.Equals("protected");
    private static bool IsPublicOrProtected(Method targetMethod) => IsPublic(targetMethod) || IsProtected(targetMethod);

    private static bool IsInHierarchy(Class fromClass, Method targetMethod)
    {
        return fromClass.GetPublicOrProtectedMethods().Contains(targetMethod);
    }

    private static void RemoveMethodFromClass(Class classEntity, Method methodEntity)
    {
        try
        {
            classEntity.RemoveMethod(methodEntity);
        }
        catch(InvalidOperationException e)
        {
            throw new InvalidOperationException("This method does not belong to this class.", e);
        }
    }

    private void ValidateMethodUsage(int methodId)
    {
        if(methodRepository.CheckIfIsUsed(methodId))
        {
            throw new InvalidOperationException("Method is being used and cannot be removed.");
        }
    }

    private Method GetMethod(int methodId, string exceptionMessage = "Method not found.")
    {
        var methodEntity = methodRepository.GetById(methodId);
        if(methodEntity == null)
        {
            throw new ArgumentException(exceptionMessage);
        }

        return methodEntity;
    }

    private Class GetClass(int classId)
    {
        var classEntity = classRepository.GetById(classId);
        if(classEntity == null)
        {
            throw new ArgumentException("Class not found.");
        }

        return classEntity;
    }

    private static void CheckMethodBelongsToClass(Class classEntity, Method methodEntity)
    {
        if(!classEntity.Methods.Contains(methodEntity))
        {
            throw new InvalidOperationException("This method does not belong to this class.");
        }
    }

    #endregion
}
