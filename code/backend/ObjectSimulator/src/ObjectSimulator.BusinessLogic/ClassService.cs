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
    public ClassDto CreateClass(ClassDto classDto) => ConvertClassClassDto(
        CreateClass(ConvertToClassDtoToClassDataDto(classDto),
            classDto.Attributes.ConvertAll(x =>
                new AddAttributeArgs(x.Name, x.IsStatic, x.ReferenceType.Name, x.InstanceType.Name, (int)x.AccessType,
                    x.Id ?? 0)),
            classDto.Methods.ConvertAll(x => new AddMethodArgs(x.Name,
                x.IsAbstract, x.IsSealed, x.IsStatic, x.IsVirtual, x.IsOverride,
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
        var baseClass = addClassInitialData.BaseClass != null
            ? GetBaseClass(addClassInitialData)
            : GetClassFromRepository(Class.ObjectClassId);

        var namespaceEntity = GetNamespace(addClassInitialData);

        classBuilder.Reset();
        classBuilder.SetInitialValues(addClassInitialData.Name!, addClassInitialData.IsAbstract,
            addClassInitialData.IsSealed, baseClass, namespaceEntity);

        namespaceEntity.AddSimulatedType(classBuilder.GetClass());

        AddAttributesToClass(attributes);

        var createdMethods = CreateMethods(classBuilder.GetClass(), methods);
        createdMethods.ForEach(classBuilder.AddMethod);

        Class ret = classBuilder.GetClass();

        classRepository.Add(ret);

        return ret;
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

        CheckClassUsage(id, "Cannot delete a class that is being used by other class.");

        classRepository.Delete(classToDelete);
    }

    public void ModifyClass(int id, AddClassInitialDataArgs newInitialData)
    {
        Class classEntity = classRepository.GetById(id) ?? throw new ResourceNotFoundException("Class not found.");

        CheckClassUsage(id, "Cannot modify a class that is being used by other class.");

        classEntity.Name = newInitialData.Name ?? classEntity.Name;
        classEntity.IsAbstract = newInitialData.IsAbstract;
        classEntity.IsSealed = newInitialData.IsSealed;
        classEntity.BaseClass = newInitialData.BaseClass == null ? classEntity.BaseClass : GetBaseClass(newInitialData);

        if(newInitialData.Name != null)
        {
            var namespaceEntity = GetNamespace(newInitialData);
            namespaceEntity.AddSimulatedType(classEntity);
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

    #region Private Auxiliary Methods

    private void AddAttributesToClass(List<AddAttributeArgs> attributes)
    {
        foreach(AddAttributeArgs attribute in attributes)
        {
            classBuilder.AddAttribute(attribute.Name, attribute.IsStatic, simulatedTypeRepository.GetByName(attribute.ReferenceType)!,
                simulatedTypeRepository.GetByName(attribute.InstanceType)!,
                accessTypeRepository.GetAccessById(attribute.AccessType)!);
        }
    }

    private void CheckClassUsage(int id, string errorMessage)
    {
        if(classRepository.IsBeingUsed(id))
        {
            throw new BusinessException(errorMessage);
        }
    }

    private Class GetBaseClass(AddClassInitialDataArgs newInitialData)
    {
        Class? baseClass = classRepository.GetByName(newInitialData.BaseClass!);
        if(baseClass == null)
        {
            throw new ResourceNotFoundException($"Base class {newInitialData.BaseClass} not found.");
        }

        return baseClass;
    }

    private Namespace GetNamespace(AddClassInitialDataArgs newInitialData)
    {
        var namespaceEntity = namespaceRepository.GetByName(newInitialData.NamespaceName!);
        if(namespaceEntity == null)
        {
            throw new ResourceNotFoundException($"Namespace {newInitialData.NamespaceName} not found.");
        }

        return namespaceEntity;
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

    private static AddClassInitialDataArgs ConvertToClassDtoToClassDataDto(ClassDto classDto) =>
        classDto.BaseClass == null
            ? new AddClassInitialDataArgs(classDto.Name, classDto.IsAbstract, classDto.IsSealed, null,
                classDto.Namespace.Name)
            : new AddClassInitialDataArgs(classDto.Name, classDto.IsAbstract, classDto.IsSealed,
                classDto.BaseClass.Name, classDto.Namespace.Name);

    private static ClassDto ConvertClassClassDto(Class classInstance) => classInstance.BaseClass == null
        ? new ClassDto(classInstance.Id, classInstance.Name, classInstance.IsAbstract, classInstance.IsSealed, null,
            Namespace.ToDto(classInstance.Namespace), [],
            [])
        : new ClassDto(classInstance.Id, classInstance.Name, classInstance.IsAbstract, classInstance.IsSealed,
            ConvertClassClassDto(classInstance.BaseClass), Namespace.ToDto(classInstance.Namespace), [], []);

    #endregion
}
