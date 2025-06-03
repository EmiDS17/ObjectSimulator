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
    IAccessTypeRepository accessTypeRepository)
    : IMethodService
{
    public int AddMethod(int classId, AddMethodArgs args)
    {
        Class classEntity = GetClass(classId);

        SimulatedType returnType = GetSimulatedType(args.ReturnTypeName);

        Access accessType = GetAccessType(args.AccessTypeName);

        var method = new CompositeMethod(args.MethodName, args.IsAbstract, args.IsSealed, null, returnType, accessType);
        classEntity.AddMethod(method);

        AddParametersToMethod(method, args.Parameters);

        AddLocalVariablesToMethod(method, args.LocalVariables);

        ValidateAndAddInnerMethodCalls(args.InnerMethodCalls, classEntity, method);

        classRepository.Update(classEntity);

        return method.Id;
    }

    public void AddParameter(int methodId, AddParameterArgs args)
    {
        Method method = GetMethod(methodId);

        AddParameterToMethod(method, args);

        methodRepository.Update(method);
    }

    public void AddLocalVariable(int methodId, AddLocalVariableArgs args)
    {
        Method method = GetMethod(methodId);

        AddLocalVariableToMethod(method, args);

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

        ValidateAndAddInnerMethodCall(args, classEntity, methodEntity);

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

    private Method GetMethod(int methodId, string exceptionMessage = "Method not found.")
    {
        var methodEntity = methodRepository.GetById(methodId) ??
                           throw new ResourceNotFoundException(exceptionMessage);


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

    #endregion

    #region Method Reachability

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

    #endregion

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

    #region AddToLists

    private void AddParameterToMethod(Method method, AddParameterArgs arg)
    {
        var type = GetSimulatedType(arg.SimulatedTypeName);
        var parameter = new Parameter(arg.ParameterName, type);
        method.AddParameter(parameter);
    }

    private void AddParametersToMethod(Method method, List<AddParameterArgs> args)
    {
        foreach(var arg in args)
        {
            AddParameterToMethod(method, arg);
        }
    }

    private void AddLocalVariableToMethod(Method method, AddLocalVariableArgs arg)
    {
        var referenceType = GetSimulatedType(arg.ReferenceTypeName);
        var instanceType = simulatedTypeRepository.GetByName(arg.InstanceTypeName);
        if(instanceType == null)
        {
            throw new ResourceNotFoundException($"Type '{arg.InstanceTypeName}' not found.");
        }

        var localVariable = new LocalVariable(arg.LocalVariableName, referenceType, instanceType);
        method.AddLocalVariable(localVariable);
    }

    private void AddLocalVariablesToMethod(Method method, List<AddLocalVariableArgs> args)
    {
        foreach(var arg in args)
        {
            AddLocalVariableToMethod(method, arg);
        }
    }

    private void ValidateAndAddInnerMethodCall(AddInnerMethodCallArgs args, Class classEntity, Method methodEntity)
    {
        var innerMethodToAdd = GetMethod(args.InnerMethodId, "Inner method not found.");

        if(!IsReachableMethod(classEntity, methodEntity, innerMethodToAdd))
        {
            throw new BusinessException("This method call is not reachable from the current method.");
        }

        methodEntity.AddInnerMethod(args.CallerName, innerMethodToAdd);
    }

    private void ValidateAndAddInnerMethodCalls(List<AddInnerMethodCallArgs> args, Class classEntity,
        CompositeMethod method)
    {
        foreach(var innerMethodCall in args)
        {
            ValidateAndAddInnerMethodCall(innerMethodCall, classEntity, method);
        }
    }

    #endregion

    #endregion
}
