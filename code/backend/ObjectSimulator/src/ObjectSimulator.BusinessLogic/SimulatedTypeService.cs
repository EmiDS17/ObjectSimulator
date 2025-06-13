using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class SimulatedTypeService : ISimulatedTypeService
{
    private ISimulatedTypeRepository _simulatedTypeRepository;
    private IMethodRepository _methodRepository;
    private ITransformersRepository _transformerRepository;
    
    public SimulatedTypeService(
        ISimulatedTypeRepository simulatedTypeRepository,
        IMethodRepository methodRepository,
        ITransformersRepository transformerRepository)
    {
        _simulatedTypeRepository = simulatedTypeRepository;
        _methodRepository = methodRepository;
        _transformerRepository = transformerRepository;
    }
    
    public ExecutedMethodResultDto ExecuteMethod(int referenceId, ExecuteMethodDto args)
    {
        SimulatedType referenceType = GetReferenceType(referenceId);

        SimulatedType objectType = GetObjectType(args.ObjectId);

        ValidateObjectInstantiation(objectType, referenceType);

        Method method = GetMethod(args);

        EnsureMethodIsAccessibleFromReferenceType(referenceType, method);

        var result = $"{referenceType.Name}.{method.Execute()}";

        return _transformerRepository.GetTransformerByName(args.TransformerName)!.Transform(result);
    }
    
    private static void EnsureMethodIsAccessibleFromReferenceType(SimulatedType referenceType, Method method)
    {
        if(!referenceType.GetPublicMethods().Contains(method))
        {
            throw new BusinessException($"This method is not accessible from {referenceType.Name}.");
        }
    }

    private Method GetMethod(ExecuteMethodDto args) => _methodRepository.GetById(args.MethodId) ??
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

    private SimulatedType GetObjectType(int objectId) => _simulatedTypeRepository.GetById(objectId) ??
                                                 throw new ResourceNotFoundException(
                                                     $"Object type with ID {objectId} not found.");

    private SimulatedType GetReferenceType(int referenceId) => _simulatedTypeRepository.GetById(referenceId) ??
                                                       throw new ResourceNotFoundException(
                                                           $"Reference type with ID {referenceId} not found.");
}
