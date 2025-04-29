using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;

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
        throw new NotImplementedException();
    }
}
