using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class InterfaceService : IInterfaceService
{
    private readonly IInterfaceRepository _interfaceRepository;
    private readonly IAccessTypeRepository _accessTypeRepository;
    private readonly ISimulatedTypeRepository _simulatedTypeRepository;

    private const string PublicAccessTypeName = "public";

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

        Access publicAccessType = GetPublicAccessType();

        var interfaceEntity = new Interface(args.Name);
        foreach(var methodArgs in args.Methods)
        {
            SimulatedType returnType = GetSimulatedTypeByName(methodArgs.ReturnTypeName);

            var method = new CompositeMethod(
                methodArgs.MethodName,
                false,
                false,
                null,
                returnType,
                publicAccessType
            );

            foreach(var parameterArgs in methodArgs.Parameters)
            {
                var parameterType = GetSimulatedTypeByName(parameterArgs.SimulatedTypeName);

                method.AddParameter(new Parameter(parameterArgs.ParameterName, parameterType));
            }

            interfaceEntity.AddMethod(method);
        }

        _interfaceRepository.Add(interfaceEntity);

        return interfaceEntity.Id;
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

    private SimulatedType GetSimulatedTypeByName(string simulatedTypeName)
    {
        var simulatedType = _simulatedTypeRepository.GetByName(simulatedTypeName);
        if(simulatedType == null)
        {
            throw new ResourceNotFoundException($"Type '{simulatedTypeName}' not found.");
        }

        return simulatedType;
    }

    private Access GetPublicAccessType()
    {
        var publicAccessType = _accessTypeRepository.GetAccessByName(PublicAccessTypeName);
        if(publicAccessType == null)
        {
            throw new ResourceNotFoundException($"Access type '{PublicAccessTypeName}' not found.");
        }

        return publicAccessType;
    }

    #endregion
}
