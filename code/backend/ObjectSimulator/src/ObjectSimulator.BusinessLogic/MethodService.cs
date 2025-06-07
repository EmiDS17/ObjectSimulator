using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class MethodService(
    IClassRepository classRepository,
    IMethodRepository methodRepository,
    ISimulatedTypeRepository simulatedTypeRepository,
    IAccessTypeRepository accessTypeRepository, IMethodConstructionHelper methodConstructionHelper)
    : IMethodService
{
    public int AddMethod(int classId, AddMethodArgs args)
    {
        Class classEntity = GetClass(classId);

        SimulatedType returnType = GetSimulatedType(args.ReturnTypeName);

        Access accessType = GetAccessType(args.AccessTypeName);

        var method = new CompositeMethod(args.MethodName, args.IsAbstract, args.IsSealed, null, returnType, accessType);
        classEntity.AddMethod(method);

        methodConstructionHelper.AddParameters(method, args.Parameters);

        methodConstructionHelper.AddLocalVariables(method, args.LocalVariables);

        methodConstructionHelper.AddInnerMethodCalls(classEntity, method, args.InnerMethodCalls);

        classRepository.Update(classEntity);

        return method.Id;
    }

    public void AddParameter(int methodId, AddParameterArgs args)
    {
        Method method = GetMethod(methodId);

        methodConstructionHelper.AddParameters(method, [args]);

        methodRepository.Update(method);
    }

    public void AddLocalVariable(int methodId, AddLocalVariableArgs args)
    {
        Method method = GetMethod(methodId);

        methodConstructionHelper.AddLocalVariables(method, [args]);

        methodRepository.Update(method);
    }

    public void RemoveMethod(int classId, int methodId)
    {
        Class classEntity = GetClass(classId);

        Method methodEntity = GetMethod(methodId);

        ValidateMethodUsage(methodId);

        RemoveMethodFromClass(classEntity, methodEntity);

        methodRepository.Delete(methodEntity);
    }

    public void AddInnerMethodCall(int classId, int methodId, AddInnerMethodCallArgs args)
    {
        var classEntity = GetClass(classId);

        var methodEntity = GetMethod(methodId);

        CheckMethodBelongsToClass(classEntity, methodEntity);
        
        

        methodRepository.Update(methodEntity);
    }

    #region Auxiliary Methods

    #region Getters

    private SimulatedType GetSimulatedType(string simulatedTypeName)
    {
        var simulatedType = simulatedTypeRepository.GetByName(simulatedTypeName) ??
                            throw new ResourceNotFoundException($"Type '{simulatedTypeName}' not found.");
        return simulatedType;
    }

    private Method GetMethod(int methodId)
    {
        var methodEntity = methodRepository.GetById(methodId) ??
                           throw new ResourceNotFoundException("Method not found.");


        return methodEntity;
    }

    private Class GetClass(int classId)
    {
        var classEntity = classRepository.GetById(classId) ??
                          throw new ResourceNotFoundException("Class not found.");

        return classEntity;
    }

    private Access GetAccessType(string accessTypeName)
    {
        var accessType = accessTypeRepository.GetAccessByName(accessTypeName) ??
                         throw new ResourceNotFoundException($"Access type '{accessTypeName}' not found.");

        return accessType;
    }

    #region Method Validation

    private void ValidateMethodUsage(int methodId)
    {
        if(methodRepository.CheckIfIsUsed(methodId))
        {
            throw new BusinessException("Method is being used and cannot be removed.");
        }
    }

    private static void CheckMethodBelongsToClass(Class classEntity, Method methodEntity)
    {
        if(!classEntity.Methods.Contains(methodEntity))
        {
            throw new BusinessException("This method does not belong to this class.");
        }
    }

    private static void RemoveMethodFromClass(Class classEntity, Method methodEntity)
    {
        try
        {
            classEntity.RemoveMethod(methodEntity);
        }
        catch(ResourceNotFoundException e)
        {
            throw new BusinessException("This method does not belong to this class.", e);
        }
    }

    #endregion
    #endregion

    #endregion
}
