using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class InterfaceService(
    IInterfaceRepository interfaceRepository,
    IAccessTypeRepository accessTypeRepository,
    ISimulatedTypeRepository simulatedTypeRepository,
    INamespaceRepository namespaceRepository)
    : IInterfaceService
{
    public int AddInterface(AddInterfaceArgs args)
    {
        ValidateInterfaceExistence(args);

        var namespaceEntity = namespaceRepository.GetByName(args.NamespaceName);
        if(namespaceEntity == null)
        {
            throw new ResourceNotFoundException($"Namespace '{args.NamespaceName}' not found.");
        }

        var interfaceEntity = new Interface(args.Name, namespaceEntity);
        namespaceEntity.AddSimulatedType(interfaceEntity);

        AddMethodsToInterface(args, interfaceEntity);

        interfaceRepository.Add(interfaceEntity);

        return interfaceEntity.Id;
    }

    public void RemoveInterface(int interfaceId)
    {
        var interfaceToRemove = GetInterfaceById(interfaceId);

        if(interfaceRepository.IsBeingUsed(interfaceId))
        {
            throw new InvalidResourceException(
                $"Cannot remove interface '{interfaceToRemove.Name}' because it is being used.");
        }

        interfaceRepository.Delete(interfaceToRemove);
    }

    public InterfaceListDto GetAllInterfaces()
    {
        var interfaces = interfaceRepository.GetAll();
        var interfaceListDto = ConvertInterfacesToAddArgsList(interfaces);

        return new InterfaceListDto(interfaceListDto);
    }

    #region Private Auxiliary Methods

    private void ValidateInterfaceExistence(AddInterfaceArgs args)
    {
        var existingInterface = interfaceRepository.GetByName(args.Name);
        if(existingInterface != null)
        {
            throw new InvalidResourceException($"An interface with the name '{args.Name}' already exists.");
        }
    }

    private static List<AddInterfaceArgs> ConvertInterfacesToAddArgsList(List<Interface> interfaces)
    {
        return interfaces.Select(i => new AddInterfaceArgs(
            i.Name,
            i.Namespace.Name,
            i.Methods.Select(m => new AddInterfaceMethodArgs(
                m.Name,
                m.ReturnType.Name,
                m.Parameters.Select(p => new AddParameterArgs(p.Name, p.ReferenceType.Name)).ToList()
            )).ToList()
        )).ToList();
    }


    private SimulatedType GetSimulatedTypeByName(string simulatedTypeName)
    {
        var simulatedType = simulatedTypeRepository.GetByName(simulatedTypeName);
        if(simulatedType == null)
        {
            throw new ResourceNotFoundException($"Type '{simulatedTypeName}' not found.");
        }

        return simulatedType;
    }

    private Access GetPublicAccessType()
    {
        var publicAccessType = accessTypeRepository.GetAccessById(Access.PublicAccessId);
        if(publicAccessType == null)
        {
            throw new ResourceNotFoundException("Access type 'public' not found.");
        }

        return publicAccessType;
    }

    private void AddParametersToMethod(AddInterfaceMethodArgs methodArgs, CompositeMethod method)
    {
        foreach(var parameterArgs in methodArgs.Parameters)
        {
            AddParameterToMethod(parameterArgs, method);
        }
    }

    private void AddParameterToMethod(AddParameterArgs parameterArgs, CompositeMethod method)
    {
        var parameterType = GetSimulatedTypeByName(parameterArgs.ReferenceTypeName);

        method.AddParameter(new Parameter(parameterArgs.ParameterName, parameterType));
    }

    private void AddMethodsToInterface(AddInterfaceArgs args, Interface interfaceEntity)
    {
        foreach(var methodArgs in args.Methods)
        {
            AddMethodToInterface(methodArgs, interfaceEntity);
        }
    }

    private void AddMethodToInterface(AddInterfaceMethodArgs methodArgs,
        Interface interfaceEntity)
    {
        Access publicAccessType = GetPublicAccessType();
        SimulatedType returnType = GetSimulatedTypeByName(methodArgs.ReturnTypeName);

        var method = new CompositeMethod(
            methodArgs.MethodName,
            false,
            false, false, false, false,
            null,
            returnType,
            publicAccessType
        );

        AddParametersToMethod(methodArgs, method);

        interfaceEntity.AddMethod(method);
    }

    private Interface GetInterfaceById(int interfaceId)
    {
        var interfaceToRemove = interfaceRepository.GetById(interfaceId);
        if(interfaceToRemove == null)
        {
            throw new ResourceNotFoundException($"Interface with ID '{interfaceId}' not found.");
        }

        return interfaceToRemove;
    }

    #endregion
}
