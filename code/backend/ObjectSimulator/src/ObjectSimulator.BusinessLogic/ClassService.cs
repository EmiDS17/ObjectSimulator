using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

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

    private Method GetMethod(int methodId)
    {
        var methodEntity = methodRepository.GetById(methodId);
        if(methodEntity == null)
        {
            throw new ArgumentException("Method not found.");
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

    #endregion
}
