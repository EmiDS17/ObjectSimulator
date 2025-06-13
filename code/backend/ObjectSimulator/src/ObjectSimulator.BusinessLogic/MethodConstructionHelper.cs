using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class MethodConstructionHelper(
    ISimulatedTypeRepository simulatedTypeRepository,
    IMethodRepository methodRepository, IMethodReachabilityValidator methodReachabilityValidator, IParameterInstanceValidator parameterInstanceValidator) : IMethodConstructionHelper
{
    public void AddParameters(Method method, List<AddParameterArgs> args)
    {
        foreach(var arg in args)
        {
            AddParameter(method, arg);
        }
    }

    public void AddLocalVariables(Method method, List<AddLocalVariableArgs> args)
    {
        foreach(var arg in args)
        {
            AddLocalVariable(method, arg);
        }
    }

    public void AddInnerMethodCalls(Class @class, Method method, List<AddInnerMethodCallArgs> args)
    {
        foreach(var innerMethodCall in args)
        {
            AddInnerMethodCall(@class, method, innerMethodCall);
        }
    }

    private SimulatedType GetSimulatedType(string simulatedTypeName)
    {
        var simulatedType = simulatedTypeRepository.GetByName(simulatedTypeName) ??
                            throw new ResourceNotFoundException($"Type '{simulatedTypeName}' not found.");
        return simulatedType;
    }

    private Method GetMethod(int methodId)
    {
        var methodEntity = methodRepository.GetById(methodId) ??
                           throw new ResourceNotFoundException("Inner method not found");

        return methodEntity;
    }

    private void AddParameter(Method method, AddParameterArgs arg)
    {
        var type = GetSimulatedType(arg.ReferenceTypeName);
        var parameter = new Parameter(arg.ParameterName, type);
        method.AddParameter(parameter);
    }

    private void AddLocalVariable(Method method, AddLocalVariableArgs arg)
    {
        var referenceType = GetSimulatedType(arg.ReferenceTypeName);
        var instanceType = GetSimulatedType(arg.InstanceTypeName);
        var localVariable = new LocalVariable(arg.LocalVariableName, referenceType, instanceType);
        method.AddLocalVariable(localVariable);
    }

    private void AddInnerMethodCall(Class classEntity, Method methodEntity, AddInnerMethodCallArgs args)
    {
        var innerMethodToAdd = GetMethod(args.InnerMethodId);

        if(!methodReachabilityValidator.IsReachable(classEntity, methodEntity, innerMethodToAdd))
        {
            throw new BusinessException("This method call is not reachable from the current method.");
        }

        var instances = new List<ParameterInstance>();
        foreach(var parameterInstance in args.ParameterInstances)
        {
            var type = GetSimulatedType(parameterInstance.InstanceTypeName);
            var instance = new ParameterInstance(parameterInstance.ParameterName, type);
            instances.Add(instance);
        }
        
        parameterInstanceValidator.Validate(innerMethodToAdd.Parameters, instances);

        methodEntity.AddInnerMethod(args.CallerName, innerMethodToAdd, instances);
    }
}
