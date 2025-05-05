using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.BusinessLogic.Abstractions.DTOS;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class ClassService : IClassService
{
    private readonly IClassRepository _classRepository;
    private readonly IClassBuilder _classBuilder;
    private readonly IAccessTypeRepository _accessTypeRepository;
    private readonly IMethodRepository _methodRepository;
    
    
    public ClassService(IClassRepository classRepository, IClassBuilder classBuilder, IAccessTypeRepository accessTypeRepository,
        IMethodRepository methodRepository)
    {
        _classRepository = classRepository;
        _accessTypeRepository = accessTypeRepository;
        _classBuilder = classBuilder;
        _methodRepository = methodRepository;
    }
    
    public Class CreateClass(ClassDataDto classData, List<ClassAttributeDto> attributes, List<ClassMethodDto> methods)
    {
        _classBuilder.reset();
        
        _classBuilder.setInitialValues(classData.Name!, classData.IsAbstract, classData.IsSealed, null);
        
        foreach (var attribute in attributes)
        {
            _classBuilder.addAttribute(attribute.Name!,_classRepository.GetByName(attribute.SimulatedType)  , _accessTypeRepository.GetAccessType(attribute.AccessType));
        }
        
        foreach (var method in methods)
        {
            var parameters = method.Parameters
                .Select(parameterDto => new Parameter
                {
                    Name = parameterDto.Name,
                    SimulatedType = _classRepository.GetByName(parameterDto.SimulatedType),
                    
                })
                .ToList();
            var localVariables = method.LocalVariables.Select(localvariableDto => new LocalVariable
            {
                Name = localvariableDto.Name,
                SimulatedType = _classRepository.GetByName(localvariableDto.SimulatedType),
            }).ToList();
            var innerMethodLinks = method.InnerMethods!.Select(innerMethodLinkDto => new InnerMethodLink
            {
                Source = innerMethodLinkDto.Source,
                InnerMethod = _methodRepository.GetById(innerMethodLinkDto.innerMethodId)!,
                InnerMethodId = innerMethodLinkDto.innerMethodId
                
            }).ToList();
            
            _classBuilder.addMethod(method.Name!, method.IsAbstract, method.IsSealed, _classRepository.GetByName(method.SimulatedType),_accessTypeRepository.GetAccessType(method.AccessType), parameters, localVariables, innerMethodLinks);
        }
        
        var retorno = _classBuilder.getClass();
        
        _classRepository.Add(retorno);
        
        return retorno;
        
    }
    public ClassListDto GetAllClasses()
    {
        var classes = _classRepository.GetAll();

        var classDtos = classes.Select(c => new ClassBasicInfoDto { ClassId = c.Id, ClassName = c.Name }).ToList();

        return new ClassListDto(classDtos);
    }

    public ClassDto GetClass(int classId)
    {
        var classEntity = _classRepository.GetById(classId);
        if(classEntity == null)
        {
            throw new ArgumentException($"Class with ID {classId} not found.");
        }

        var classDto = Class.ToDto(classEntity);

        return classDto;
    }  
    
    
    
    
    
    public void DeleteClass(string name)
    {
        var classToDelete = _classRepository.GetByName(name);
        if (classToDelete != null)
        {
            if (_classRepository.IsBeingUsed(name))
            {
                throw new Exception("Cannot delete a class that is being used by other class.");
            }
            _classRepository.Delete(classToDelete.Id);
        }
        else
        {
            throw new NullReferenceException("Class not found.");
        }
    }
    
    public void ModifyClass(string name,ClassDataDto newData)
    {
        var Class =_classRepository.GetByName(name);

        if(Class != null && !_classRepository.IsBeingUsed(Class.Name))
        {
            Class.Name = newData.Name;
            Class.IsAbstract = newData.IsAbstract;
            Class.IsSealed = newData.IsSealed;
            _classRepository.Update(Class);

            return;
        }
        else if(Class == null)
        {
            throw new NullReferenceException("Class not found.");
        }else
        {
            throw new Exception("Cannot modify a class that is being use by other class.");
            
        }

    }
    
}
