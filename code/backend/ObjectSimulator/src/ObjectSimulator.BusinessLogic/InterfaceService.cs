using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic;

public class InterfaceService : IInterfaceService
{
    private readonly IInterfaceRepository _interfaceRepository;
    private readonly IAccessTypeRepository _accessTypeRepository;
    private readonly ISimulatedTypeRepository _simulatedTypeRepository;

    public InterfaceService(IInterfaceRepository interfaceRepository,
        IAccessTypeRepository accessTypeRepository,
        ISimulatedTypeRepository simulatedTypeRepository)
    {
        _interfaceRepository = interfaceRepository;
        _accessTypeRepository = accessTypeRepository;
        _simulatedTypeRepository = simulatedTypeRepository;
    }

    public int AddInterface(AddInterfaceArgs args)
    {
        throw new NotImplementedException();
    }

    public void RemoveInterface(int interfaceId)
    {
        throw new NotImplementedException();
    }
}
