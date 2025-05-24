using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;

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
        ValidateInterfaceExistence(args);
        
        var publicAccessType = _accessTypeRepository.GetAccessByName("public");
        if (publicAccessType == null)
        {
            throw new ResourceNotFoundException("Access type 'public' not found.");
        }

        throw new NotImplementedException();
    }

    public void RemoveInterface(int interfaceId)
    {
        throw new NotImplementedException();
    }

    #region Private Auxiliary Methods

    private void ValidateInterfaceExistence(AddInterfaceArgs args)
    {
        var existingInterface = _interfaceRepository.GetByName(args.Name);
        if(existingInterface != null)
        {
            throw new InvalidResourceException($"An interface with the name '{args.Name}' already exists.");
        }
    }

    #endregion
}
