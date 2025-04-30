using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.BusinessLogic;

public class MethodService(IMethodRepository methodRepository, ISimulatedTypeRepository simulatedTypeRepository)
    : IMethodService
{
    public void AddParameter(AddParameterArgs args)
    {
        Method method = GetMethod(args.MethodId);

        SimulatedType simulatedType = GetSimulatedType(args.SimulatedTypeName);

        var parameter = new Parameter(args.ParameterName, simulatedType);
        method.Parameters.Add(parameter);
        methodRepository.Update(method);
    }

    public void AddLocalVariable(int methodId, string localVariableName, string simulatedTypeName)
    {
        var method = methodRepository.GetById(methodId);

        var simulatedType = simulatedTypeRepository.GetByName(simulatedTypeName);

        var localVariable = new LocalVariable(localVariableName, simulatedType!);
        method!.LocalVariables.Add(localVariable);
        methodRepository.Update(method);
    }

    private SimulatedType GetSimulatedType(string simulatedTypeName)
    {
        var simulatedType = simulatedTypeRepository.GetByName(simulatedTypeName);
        if(simulatedType == null)
        {
            throw new ArgumentException($"Type '{simulatedTypeName}' not found.");
        }

        return simulatedType;
    }

    private Method GetMethod(int methodId)
    {
        var method = methodRepository.GetById(methodId);
        if(method == null)
        {
            throw new ArgumentException("Method not found.");
        }

        return method;
    }
}
