using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class MethodService : IMethodService
{
    private readonly IMethodRepository _methodRepository;
    private readonly ISimulatedTypeRepository _simulatedTypeRepository;
    
    public MethodService(IMethodRepository methodRepository, ISimulatedTypeRepository simulatedTypeRepository)
    {
        _methodRepository = methodRepository;
        _simulatedTypeRepository = simulatedTypeRepository;
    }
    
    public void AddParameter(int methodId, string parameterName, string simulatedTypeName)
    {
        Method method = GetMethod(methodId);

        SimulatedType simulatedType = GetSimulatedType(simulatedTypeName);

        var parameter = new Parameter(parameterName, simulatedType);
        method.Parameters.Add(parameter);
        _methodRepository.Update(method);
    }

    private SimulatedType GetSimulatedType(string simulatedTypeName)
    {
        var simulatedType = _simulatedTypeRepository.GetByName(simulatedTypeName);
        if (simulatedType == null)
        {
            throw new ArgumentException($"Type '{simulatedTypeName}' not found.");
        }

        return simulatedType;
    }

    private Method GetMethod(int methodId)
    {
        var method = _methodRepository.GetById(methodId);
        if (method == null)
        {
            throw new ArgumentException("Method not found.");
        }

        return method;
    }
}
