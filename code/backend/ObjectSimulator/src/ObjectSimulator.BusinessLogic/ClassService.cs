using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class ClassService(
    IClassRepository classRepository,
    IClassBuilder classBuilder,
    IAccessTypeRepository accessTypeRepository,
    IMethodRepository methodRepository,
    ISimulatedTypeRepository simulatedTypeRepository,
    IInterfaceRepository interfaceRepository,
    IMethodFactory methodFactory,
    ITransformersRepository transformerRepository,
    INamespaceRepository namespaceRepository) : IClassService
{
    public ClassDto CreateClass(ClassDto classDto) => ConverClassClassDto(
        CreateClass(ConverToClassDtoToClassDataDto(classDto),
            classDto.Attributes.ConvertAll(x =>
                new AddAttributeArgs(x.Name, x.ReferenceType.Name, x.InstanceType.Name, (int)x.AccessType,
                    x.Id ?? 0)),
            classDto.Methods.ConvertAll(x => new AddMethodArgs(x.Name,
                x.IsAbstract, x.IsSealed,
                x.ReturnType.Name, nameof(x.AccessType),
                x.Parameters.ConvertAll(p => new AddParameterArgs(p.Name, p.SimulatedType.Name)),
                x.LocalVariables.ConvertAll(lv =>
                    new AddLocalVariableArgs(lv.Name, lv.ReferenceType.Name, lv.InstanceType.Name)),
                x.InnerMethods.ConvertAll(im =>
                    new AddInnerMethodCallArgs(im.Id ?? 0, im.Source))
            )))
    );

    public Class CreateClass(AddClassInitialDataArgs addClassInitialData, List<AddAttributeArgs> attributes,
        List<AddMethodArgs> methods)
    {
        Class baseClass;
        if(addClassInitialData.BaseClass != null)
        {
            baseClass = classRepository.GetByName(addClassInitialData.BaseClass) ??
                        throw new ResourceNotFoundException($"Base class {addClassInitialData.BaseClass} not found.");
        }
        else
        {
            baseClass = GetClassFromRepository(Class.ObjectClassId);
        }

        var namespaceEntity = namespaceRepository.GetByName(addClassInitialData.NamespaceName!);
        if(namespaceEntity == null)
        {
            throw new ResourceNotFoundException($"Namespace {addClassInitialData.NamespaceName} not found.");
        }

        classBuilder.Reset();
        classBuilder.SetInitialValues(addClassInitialData.Name!, addClassInitialData.IsAbstract,
            addClassInitialData.IsSealed, baseClass, namespaceEntity);

        foreach(AddAttributeArgs attribute in attributes)
        {
            classBuilder.AddAttribute(attribute.Name, simulatedTypeRepository.GetByName(attribute.ReferenceType)!,
                simulatedTypeRepository.GetByName(attribute.InstanceType)!,
                accessTypeRepository.GetAccessById(attribute.AccessType)!);
        }

        foreach(var method in methods)
        {
            var methodToAdd = methodFactory.CreateMethod(classBuilder.GetClass(), method);

            classBuilder.AddMethod(methodToAdd);
        }

        Class retorno = classBuilder.GetClass();
        namespaceEntity.AddSimulatedType(retorno);

        classRepository.Add(retorno);

        return retorno;
    }

    public ClassListDto GetAllClasses()
    {
        List<SimulatedType> classes = classRepository.GetAll();

        var classDtos = classes.Select(c => new ClassBasicInfoDto { ClassId = c.Id, ClassName = c.Name }).ToList();

        return new ClassListDto(classDtos);
    }

    public ClassDto GetClass(int classId)
    {
        Class classEntity = classRepository.GetById(classId) ??
                            throw new ResourceNotFoundException($"Class with ID {classId} not found.");
        var classDto = Class.ToDto(classEntity);

        return classDto ?? throw new BusinessException($"Could not convert Class to Dto for id: {classId}.");
    }

    public void DeleteClass(int id)
    {
        Class classToDelete = classRepository.GetById(id) ?? throw new ResourceNotFoundException("Class not found.");
        if(classRepository.IsBeingUsed(id))
        {
            throw new BusinessException("Cannot delete a class that is being used by other class.");
        }

        classRepository.Delete(classToDelete);
    }

    public void ModifyClass(int id, AddClassInitialDataArgs newInitialData)
    {
        Class classEntity = classRepository.GetById(id) ?? throw new ResourceNotFoundException("Class not found.");
        if(classRepository.IsBeingUsed(id))
        {
            throw new BusinessException("Cannot modify a class that is being use by other class.");
        }

        classEntity.Name = newInitialData.Name ?? classEntity.Name;
        classEntity.IsAbstract = newInitialData.IsAbstract;
        classEntity.IsSealed = newInitialData.IsSealed;

        if(newInitialData.BaseClass != null)
        {
            Class? baseClass = classRepository.GetByName(newInitialData.BaseClass);
            if(baseClass == null)
            {
                throw new ResourceNotFoundException($"Base class {newInitialData.BaseClass} not found.");
            }

            classEntity.BaseClass = baseClass;
        }

        if(newInitialData.NamespaceName != null)
        {
            var namespaceEntity = namespaceRepository.GetByName(newInitialData.NamespaceName);
            if(namespaceEntity == null)
            {
                throw new ResourceNotFoundException($"Namespace {newInitialData.NamespaceName} not found.");
            }
            
            classEntity.Namespace = namespaceEntity;
        }

        classRepository.Update(classEntity);
    }

    public ExecutedMethodResultDto ExecuteMethod(int referenceId, ExecuteMethodDto args)
    {
        Class referenceType = GetReferenceType(referenceId);

        Class objectType = GetObjectType(args.ObjectId);

        ValidateObjectInstantiation(objectType, referenceType);

        Method method = GetMethod(args);

        EnsureMethodIsAccessibleFromReferenceType(referenceType, method);

        var result = $"{referenceType.Name}.{method.Execute()}";

        return transformerRepository.GetTransformerByName(args.TransformerName)!.Transform(result);
    }

    public void ImplementInterface(int classId, ImplementInterfaceArgs args)
    {
        Class classInstance = GetClassFromRepository(classId);

        Interface interfaceToImplement = GetInterfaceByName(args);

        var methodsToImplement = CreateMethods(classInstance, args.Methods);

        classInstance.ImplementInterface(interfaceToImplement, methodsToImplement);

        classRepository.Update(classInstance);
    }

    public void RemoveInterfaceImplementation(int classId, int interfaceId)
    {
        var classInstance = GetClassFromRepository(classId);

        var interfaceToRemove = GetInterfaceById(interfaceId);

        if(classRepository.IsBeingUsed(classId))
        {
            throw new BusinessException(
                $"Cannot remove interface implementation from class '{classInstance.Name}' because it is being used.");
        }

        classInstance.RemoveInterface(interfaceToRemove);

        classRepository.Update(classInstance);
    }

    private Interface GetInterfaceById(int interfaceId)
    {
        var interfaceToRemove = interfaceRepository.GetById(interfaceId);
        if(interfaceToRemove == null)
        {
            throw new ResourceNotFoundException($"Interface with ID {interfaceId} not found.");
        }

        return interfaceToRemove;
    }

    private Interface GetInterfaceByName(ImplementInterfaceArgs args)
    {
        var interfaceToImplement = interfaceRepository.GetByName(args.InterfaceName);
        if(interfaceToImplement == null)
        {
            throw new ResourceNotFoundException($"Interface {args.InterfaceName} not found.");
        }

        return interfaceToImplement;
    }

    private Class GetClassFromRepository(int classId)
    {
        var classInstance = classRepository.GetById(classId);
        if(classInstance == null)
        {
            throw new ResourceNotFoundException($"Class with ID {classId} not found.");
        }

        return classInstance;
    }

    private static void EnsureMethodIsAccessibleFromReferenceType(Class referenceType, Method method)
    {
        if(!referenceType.GetPublicMethods().Contains(method))
        {
            throw new BusinessException($"This method is not accessible from {referenceType.Name}.");
        }
    }

    private Method GetMethod(ExecuteMethodDto args) => methodRepository.GetById(args.MethodId) ??
                                                       throw new ResourceNotFoundException(
                                                           $"Method with ID {args.MethodId} not found.");

    private static void ValidateObjectInstantiation(Class objectType, Class referenceType)
    {
        if(!objectType.CanBeInstantiatedBy(referenceType))
        {
            throw new BusinessException(
                $"Cannot initialize an object of type {objectType.Name} from {referenceType.Name}.");
        }
    }

    private Class GetObjectType(int objectId) => classRepository.GetById(objectId) ??
                                                 throw new ResourceNotFoundException(
                                                     $"Object type with ID {objectId} not found.");

    private Class GetReferenceType(int referenceId) => classRepository.GetById(referenceId) ??
                                                       throw new ResourceNotFoundException(
                                                           $"Reference type with ID {referenceId} not found.");

    private List<Method> CreateMethods(Class classInstance, List<AddMethodArgs> args)
    {
        var createdMethods = new List<Method>();
        foreach(var m in args)
        {
            var method = methodFactory.CreateMethod(classInstance, m);
            createdMethods.Add(method);
        }

        return createdMethods;
    }

    private static AddClassInitialDataArgs ConverToClassDtoToClassDataDto(ClassDto classDto) =>
        classDto.BaseClass == null
            ? new AddClassInitialDataArgs(classDto.Name, classDto.IsAbstract, classDto.IsSealed)
            : new AddClassInitialDataArgs(classDto.Name, classDto.IsAbstract, classDto.IsSealed,
                classDto.BaseClass.Name);

    private static ClassDto ConverClassClassDto(Class classInstance) => classInstance.BaseClass == null
        ? new ClassDto(classInstance.Id, classInstance.Name, classInstance.IsAbstract, classInstance.IsSealed, null, [],
            [])
        : new ClassDto(classInstance.Id, classInstance.Name, classInstance.IsAbstract, classInstance.IsSealed,
            ConverClassClassDto(classInstance.BaseClass), [], []);
}
