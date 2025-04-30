using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.ViewModels;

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
    
    public void AddParameter(AddParameterArgs args)
    {
        Method method = GetMethod(args.MethodId);

        SimulatedType simulatedType = GetSimulatedType(args.SimulatedTypeName);

        var parameter = new Parameter(args.ParameterName, simulatedType);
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
