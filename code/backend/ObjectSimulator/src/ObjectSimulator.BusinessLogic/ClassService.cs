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
    ISimulatedTypeRepository simulatedTypeRepository,
    IInterfaceRepository interfaceRepository,
    IMethodFactory methodFactory,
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
                    new AddInnerMethodCallArgs(im.Id ?? 0, im.Source,
                        im.ParameterInstances.ConvertAll(p =>
                            new AddParameterInstanceArgs(p.Name, p.InstanceType.Name))))
            )))
    );

    public Class CreateClass(AddClassInitialDataArgs addClassInitialData, List<AddAttributeArgs> attributes,
        List<AddMethodArgs> methods)
    {
        ValidateClassExistence(addClassInitialData);

        var baseClass = !String.IsNullOrWhiteSpace(addClassInitialData.BaseClass)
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
        List<Class> classes = classRepository.GetAll();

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
        CheckForObjectClassDeletion(id);

        Class classToDelete = classRepository.GetById(id) ?? throw new ResourceNotFoundException("Class not found.");

        CheckClassUsage(id, "Cannot delete a class that is being used by other class.");

        classRepository.Delete(classToDelete);
    }

    public void ModifyClass(int id, AddClassInitialDataArgs newInitialData)
    {
        Class classEntity = classRepository.GetById(id) ?? throw new ResourceNotFoundException("Class not found.");

        CheckClassUsage(id, "Cannot modify a class that is being used by other class.");

        ValidateClassExistence(newInitialData);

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

    private void ValidateClassExistence(AddClassInitialDataArgs addClassInitialData)
    {
        if(classRepository.GetByName(addClassInitialData.Name!) != null)
        {
            throw new BusinessException("A class with the same name already exists, use another name.");
        }
    }

    private void AddAttributesToClass(List<AddAttributeArgs> attributes)
    {
        foreach(AddAttributeArgs attribute in attributes)
        {
            classBuilder.AddAttribute(attribute.Name, attribute.IsStatic,
                simulatedTypeRepository.GetByName(attribute.ReferenceType)!,
                simulatedTypeRepository.GetByName(attribute.InstanceType)!,
                accessTypeRepository.GetAccessById(attribute.AccessType)!);
        }
    }

    private static void CheckForObjectClassDeletion(int id)
    {
        if(id == Class.ObjectClassId)
        {
            throw new BusinessException("Cannot delete the Object class.");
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
            Namespace.ToDto(classInstance.Namespace), [], [],
            [])
        : new ClassDto(classInstance.Id, classInstance.Name, classInstance.IsAbstract, classInstance.IsSealed,
            ConvertClassClassDto(classInstance.BaseClass), Namespace.ToDto(classInstance.Namespace), [], [], []);

    #endregion
}
