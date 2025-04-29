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
        var method = _methodRepository.GetById(methodId);
        var simulatedType = _simulatedTypeRepository.GetByName(simulatedTypeName);
        
        var parameter = new Parameter(parameterName, simulatedType!);
        method!.Parameters.Add(parameter);
        _methodRepository.Update(method);
    }
}
