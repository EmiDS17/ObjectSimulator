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

        if(!IsReachableMethod(methodEntity, innerMethodToAdd))
        {
            throw new NotImplementedException();
        }

        methodEntity.AddInnerMethod(args.CallerName, innerMethodToAdd);
        methodRepository.Update(methodEntity);
    }

    private static bool IsReachableMethod(Method methodEntity, Method innerMethodToAdd)
    {
        return methodEntity.Id == innerMethodToAdd.Id;
    }

    #region Auxiliary Methods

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
