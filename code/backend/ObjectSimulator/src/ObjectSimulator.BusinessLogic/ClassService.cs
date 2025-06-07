using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;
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
    IMethodConstructionHelper methodConstructionHelper) : IClassService
{
    public ClassDto CreateClass(ClassDto classDto) => ConverClassClassDto(
        CreateClass(ConverToClassDtoToClassDataDto(classDto),
            classDto.Attributes.ConvertAll(x =>
                new ClassAttributeDto(x.Name, x.ReferenceType.Name, x.InstanceType.Name, (int)x.AccessType,
                    x.Id == null ? 0 : x.Id.Value)),
            classDto.Methods.ConvertAll(x => new ClassMethodDto(x.Name, x.ReturnType.Name, (int)x.AccessType,
                x.IsAbstract, x.IsSealed,
                x.Parameters.ConvertAll(x => new MethodParameterDto(x.Name, x.SimulatedType.Name)),
                x.LocalVariables.ConvertAll(x =>
                    new MethodLocalVariableDto(x.Name, x.ReferenceType.Name, x.InstanceType.Name)),
                x.InnerMethods.ConvertAll(x =>
                    new Domain.Dtos.ClassServiceDTOs.InnerMethodLinkDto(x.Source, x.Id == null ? 0 : x.Id.Value))
            )))
    );

    public Class CreateClass(ClassDataDto classData, List<ClassAttributeDto> attributes, List<ClassMethodDto> methods)
    {
        classBuilder.Reset();

        if(classRepository.GetByName(classData.Name!) != null)
        {
            throw new BusinessException($"Class already exists, use other name.");
        }

        var baseClass = classRepository.GetByName(classData.BaseClass);

        classBuilder.SetInitialValues(classData.Name!, classData.IsAbstract, classData.IsSealed, baseClass);

        foreach(ClassAttributeDto attribute in attributes)
        {
            classBuilder.AddAttribute(attribute.Name!, simulatedTypeRepository.GetByName(attribute.ReferenceType)!,
                simulatedTypeRepository.GetByName(attribute.InstanceType)!,
                accessTypeRepository.GetAccessById(attribute.AccessType)!);
        }

        foreach(var method in methods)
        {
            var parameters = method.Parameters
                .Select(parameterDto => new Parameter
                {
                    Name = parameterDto.Name,
                    SimulatedType = simulatedTypeRepository.GetByName(parameterDto.SimulatedType) ??
                                    throw new ResourceNotFoundException(
                                        $"Could not find {parameterDto.SimulatedType} SimulatedType."),
                })
                .ToList();
            var localVariables = method.LocalVariables.Select(localvariableDto => new LocalVariable
            {
                Name = localvariableDto.Name,
                ReferenceType = simulatedTypeRepository.GetByName(localvariableDto.ReferenceType) ??
                                throw new ResourceNotFoundException(
                                    $"Could not find {localvariableDto.ReferenceType} SimulatedType."),
                InstanceType = simulatedTypeRepository.GetByName(localvariableDto.InstanceType) ??
                               throw new ResourceNotFoundException(
                                   $"Could not find {localvariableDto.InstanceType} SimulatedType.")
            }).ToList();
            var innerMethodLinks = method.InnerMethods!.Select(innerMethodLinkDto => new InnerMethodLink
            {
                Source = innerMethodLinkDto.Source,
                InnerMethod = methodRepository.GetById(innerMethodLinkDto.innerMethodId)!,
                InnerMethodId = innerMethodLinkDto.innerMethodId
            }).ToList();

            foreach(var inner in innerMethodLinks)
            {
                var isValid = false;

                foreach(var local in localVariables)
                {
                    if(local.Name == inner.Source && local.ReferenceType.GetPublicMethods().Contains(inner.InnerMethod))
                    {
                        isValid = true;
                    }
                }

                foreach(var parameter in parameters)
                {
                    if(parameter.Name == inner.Source &&
                       parameter.SimulatedType.GetPublicMethods().Contains(inner.InnerMethod))
                    {
                        isValid = true;
                    }
                }

                if(classBuilder.GetClass().Attributes.Count > 0)
                {
                    foreach(var attribute in classBuilder.GetClass().Attributes)
                    {
                        if(attribute.Name == inner.Source &&
                           attribute.ReferenceType.GetPublicMethods().Contains(inner.InnerMethod))
                        {
                            isValid = true;
                        }
                    }
                }

                if(inner.Source == "this")
                {
                    foreach(var met in classBuilder.GetClass().Methods)
                    {
                        if(met.Id == inner.InnerMethodId) { isValid = true; }
                    }

                    if(classBuilder.GetClass().GetPublicOrProtectedMethods().Contains(inner.InnerMethod))
                    {
                        isValid = true;
                    }
                }

                if(!isValid)
                {
                    throw new BusinessException("A inner method is unreachable.");
                }
            }


            classBuilder.AddMethod(method.Name!, method.IsAbstract, method.IsSealed,
                simulatedTypeRepository.GetByName(method.SimulatedType)!,
                accessTypeRepository.GetAccessById(method.AccessType)!,
                parameters, localVariables, innerMethodLinks);
        }

        Class retorno = classBuilder.GetClass();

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
        Class? classEntity = classRepository.GetById(classId);
        if(classEntity == null)
        {
            throw new ResourceNotFoundException($"Class with ID {classId} not found.");
        }

        var classDto = Class.ToDto(classEntity);

        return classDto ?? throw new BusinessException($"Could not convert Class to Dto for id: {classId}.");
    }

    public void DeleteClass(int id)
    {
        Class? classToDelete = classRepository.GetById(id);
        if(classToDelete == null)
        {
            throw new ResourceNotFoundException("Class not found.");
        }

        if(classRepository.IsBeingUsed(id))
        {
            throw new BusinessException("Cannot delete a class that is being used by other class.");
        }

        classRepository.Delete(classToDelete);
    }

    public void ModifyClass(int id, ClassDataDto newData)
    {
        Class? classEntity = classRepository.GetById(id);
        if(classEntity == null)
        {
            throw new ResourceNotFoundException("Class not found.");
        }

        if(classRepository.IsBeingUsed(id))
        {
            throw new BusinessException("Cannot modify a class that is being use by other class.");
        }

        classEntity.Name = newData.Name ?? classEntity.Name;
        classEntity.IsAbstract = newData.IsAbstract;
        classEntity.IsSealed = newData.IsSealed;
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

        return new ExecutedMethodResultDto(result);
    }

    public void ImplementInterface(int classId, ImplementInterfaceArgs args)
    {
        Class classInstance = GetClassFromRepository(classId);

        Interface interfaceToImplement = GetInterface(args);

        var methodsToImplement = CreateMethods(classInstance, args.Methods);

        classInstance.ImplementInterface(interfaceToImplement, methodsToImplement);

        classRepository.Update(classInstance);
    }

    private Interface GetInterface(ImplementInterfaceArgs args)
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

    private Method GetMethod(ExecuteMethodDto args)
    {
        var method = methodRepository.GetById(args.MethodId);
        if(method == null)
        {
            throw new ResourceNotFoundException($"Method with ID {args.MethodId} not found.");
        }

        return method;
    }

    private static void ValidateObjectInstantiation(Class objectType, Class referenceType)
    {
        if(!objectType.CanBeInstantiatedBy(referenceType))
        {
            throw new BusinessException(
                $"Cannot initialize an object of type {objectType.Name} from {referenceType.Name}.");
        }
    }

    private Class GetObjectType(int objectId)
    {
        var objectType = classRepository.GetById(objectId);
        if(objectType == null)
        {
            throw new ResourceNotFoundException($"Object type with ID {objectId} not found.");
        }

        return objectType;
    }

    private Class GetReferenceType(int referenceId)
    {
        var referenceType = classRepository.GetById(referenceId);
        if(referenceType == null)
        {
            throw new ResourceNotFoundException($"Reference type with ID {referenceId} not found.");
        }

        return referenceType;
    }

    private List<Method> CreateMethods(Class classInstance, List<AddMethodArgs> args)
    {
        var methods = new List<Method>();
        foreach(var m in args)
        {
            var method = methodFactory.CreateMethod(m);
            classInstance.AddMethod(method);

            methodConstructionHelper.AddInnerMethodCalls(classInstance, method, m.InnerMethodCalls);

            methods.Add(method);
        }

        return methods;
    }

    private static ClassDataDto ConverToClassDtoToClassDataDto(ClassDto classDto) => classDto.BaseClass == null
        ? new ClassDataDto(classDto.Name, classDto.IsAbstract, classDto.IsSealed)
        : new ClassDataDto(classDto.Name, classDto.IsAbstract, classDto.IsSealed, classDto.BaseClass.Name);

    private static ClassDto ConverClassClassDto(Class classInstance) => classInstance.BaseClass == null
        ? new ClassDto(classInstance.Id, classInstance.Name, classInstance.IsAbstract, classInstance.IsSealed, null, [],
            [])
        : new ClassDto(classInstance.Id, classInstance.Name, classInstance.IsAbstract, classInstance.IsSealed,
            ConverClassClassDto(classInstance.BaseClass), [], []);
}
