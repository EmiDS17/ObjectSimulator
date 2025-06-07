using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class MethodConstructionHelper(ISimulatedTypeRepository simulatedTypeRepository) : IMethodConstructionHelper
{
    public void AddParametersToMethod(Method method, List<AddParameterArgs> args)
    {
        foreach(var arg in args)
        {
            AddParameterToMethod(method, arg);
        }
    }

    private SimulatedType GetSimulatedType(string simulatedTypeName)
    {
        var simulatedType = simulatedTypeRepository.GetByName(simulatedTypeName) ??
                            throw new ResourceNotFoundException($"Type '{simulatedTypeName}' not found.");
        return simulatedType;
    }

    private void AddParameterToMethod(Method method, AddParameterArgs arg)
    {
        var type = GetSimulatedType(arg.SimulatedTypeName);
        var parameter = new Parameter(arg.ParameterName, type);
        method.AddParameter(parameter);
    }
}
