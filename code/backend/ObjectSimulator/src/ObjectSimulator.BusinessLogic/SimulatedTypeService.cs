using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class SimulatedTypeService(
    ISimulatedTypeRepository simulatedTypeRepository,
    IMethodRepository methodRepository,
    ITransformersRepository transformerRepository,
    IParameterInstanceValidator parameterInstanceValidator)
    : ISimulatedTypeService
{
    public ExecutedMethodResultDto ExecuteMethod(int referenceId, ExecuteMethodDto args)
    {
        SimulatedType referenceType = GetReferenceType(referenceId);

        SimulatedType objectType = GetObjectType(args.ObjectId);

        ValidateObjectInstantiation(objectType, referenceType);

        Method method = GetMethod(args);

        EnsureMethodIsAccessibleFromReferenceType(referenceType, method);

        List<ParameterInstance> instances = CreateParameterInstances(args);

        parameterInstanceValidator.Validate(method.Parameters, instances);

        var result = $"{referenceType.Name}.{method.Execute(instances)}";

        return transformerRepository.GetTransformerByName(args.TransformerName)!.Transform(result);
    }

    #region Auxiliary Methods

    private static void EnsureMethodIsAccessibleFromReferenceType(SimulatedType referenceType, Method method)
    {
        if(!referenceType.GetPublicMethods().Contains(method))
        {
            throw new BusinessException($"This method is not accessible from {referenceType.Name}.");
        }
    }

    private Method GetMethod(ExecuteMethodDto args) => methodRepository.GetById(args.MethodId) ??
                                                       throw new ResourceNotFoundException(
                                                           $"Method with ID {args.MethodId} not found.");

    private static void ValidateObjectInstantiation(SimulatedType objectType, SimulatedType referenceType)
    {
        if(!objectType.CanBeInstantiatedBy(referenceType))
        {
            throw new BusinessException(
                $"Cannot initialize an object of type {objectType.Name} from {referenceType.Name}.");
        }
    }

    private SimulatedType GetObjectType(int objectId) => simulatedTypeRepository.GetById(objectId) ??
                                                         throw new ResourceNotFoundException(
                                                             $"Object type with ID {objectId} not found.");

    private SimulatedType GetReferenceType(int referenceId) => simulatedTypeRepository.GetById(referenceId) ??
                                                               throw new ResourceNotFoundException(
                                                                   $"Reference type with ID {referenceId} not found.");

    private List<ParameterInstance> CreateParameterInstances(ExecuteMethodDto args)
    {
        var instances = new List<ParameterInstance>();
        foreach(var parameterInstance in args.ParameterInstances)
        {
            var type = simulatedTypeRepository.GetByName(parameterInstance.InstanceTypeName) ??
                       throw new ResourceNotFoundException(
                           $"Type with name {parameterInstance.InstanceTypeName} not found.");
            var instance = new ParameterInstance(parameterInstance.ParameterName, type);
            instances.Add(instance);
        }

        return instances;
    }

    #endregion
}
