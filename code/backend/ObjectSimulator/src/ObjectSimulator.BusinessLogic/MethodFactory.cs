using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class MethodFactory(
    ISimulatedTypeRepository simulatedTypeRepository,
    IAccessTypeRepository accessTypeRepository,
    IMethodConstructionHelper methodConstructionHelper)
    : IMethodFactory
{
    public Method CreateMethod(Class declaringClass, AddMethodArgs args)
    {
        var returnType = GetSimulatedType(args.ReturnTypeName);
        var accessType = GetAccessType(args.AccessTypeName);

        var method = new CompositeMethod(args.MethodName, args.IsAbstract, args.IsSealed, args.IsStatic, false, false, null, returnType, accessType);
        //ToDo: Test virtual and override properties
        methodConstructionHelper.AddParameters(method, args.Parameters);
        methodConstructionHelper.AddLocalVariables(method, args.LocalVariables);
        methodConstructionHelper.AddInnerMethodCalls(declaringClass, method, args.InnerMethodCalls);

        return method;
    }

    private SimulatedType GetSimulatedType(string simulatedTypeName)
    {
        var simulatedType = simulatedTypeRepository.GetByName(simulatedTypeName) ??
                            throw new ResourceNotFoundException($"Type '{simulatedTypeName}' not found.");
        return simulatedType;
    }

    private Access GetAccessType(string accessTypeName)
    {
        var accessType = accessTypeRepository.GetAccessByName(accessTypeName) ??
                         throw new ResourceNotFoundException($"Access type '{accessTypeName}' not found.");

        return accessType;
    }
}
