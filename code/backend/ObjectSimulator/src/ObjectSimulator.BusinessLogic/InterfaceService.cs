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
            SimulatedType returnType = SimulatedType(methodArgs);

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
                var parameterType = _simulatedTypeRepository.GetByName(parameterArgs.SimulatedTypeName);
                if(parameterType == null)
                {
                    throw new ResourceNotFoundException(
                        $"Type '{parameterArgs.SimulatedTypeName}' not found.");
                }

                method.AddParameter(new Parameter(parameterArgs.ParameterName, parameterType));
            }

            interfaceEntity.AddMethod(method);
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

    private SimulatedType SimulatedType(AddInterfaceMethodArgs methodArgs)
    {
        var returnType = _simulatedTypeRepository.GetByName(methodArgs.ReturnTypeName);
        if(returnType == null)
        {
            throw new ResourceNotFoundException($"Type '{methodArgs.ReturnTypeName}' not found.");
        }

        return returnType;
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
