using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class ClassService(IClassRepository classRepository, IClassBuilder classBuilder, IAccessTypeRepository accessTypeRepository,
    IMethodRepository methodRepository) : IClassService
{
    public Class CreateClass(ClassDataDto classData, List<ClassAttributeDto> attributes, List<ClassMethodDto> methods)
    {
        classBuilder.Reset();

        classBuilder.SetInitialValues(classData.Name!, classData.IsAbstract, classData.IsSealed, null);

        foreach(ClassAttributeDto attribute in attributes)
        {
            classBuilder.AddAttribute(attribute.Name!, classRepository.GetByName(attribute.SimulatedType), accessTypeRepository.GetAccessType(attribute.AccessType));
        }

        foreach(ClassMethodDto method in methods)
        {
            var parameters = method.Parameters
                .Select(parameterDto => new Parameter
                {
                    Name = parameterDto.Name,
                    SimulatedType = classRepository.GetByName(parameterDto.SimulatedType),

                })
                .ToList();
            var localVariables = method.LocalVariables.Select(localvariableDto => new LocalVariable
            {
                Name = localvariableDto.Name,
                SimulatedType = classRepository.GetByName(localvariableDto.SimulatedType),
            }).ToList();
            var innerMethodLinks = method.InnerMethods!.Select(innerMethodLinkDto => new InnerMethodLink
            {
                Source = innerMethodLinkDto.Source,
                InnerMethod = methodRepository.GetById(innerMethodLinkDto.innerMethodId)!,
                InnerMethodId = innerMethodLinkDto.innerMethodId

            }).ToList();

            classBuilder.AddMethod(method.Name!, method.IsAbstract, method.IsSealed, classRepository.GetByName(method.SimulatedType), accessTypeRepository.GetAccessType(method.AccessType), parameters, localVariables, innerMethodLinks);
        }

        Class retorno = classBuilder.GetClass();

        classRepository.Add(retorno);

        return retorno;

    }

    public ClassListDto GetAll()
    {
        List<Class> classes = classRepository.GetAll();

        var classDtos = classes.Select(c => new ClassBasicInfoDto { ClassId = c.Id, ClassName = c.Name }).ToList();

        return new ClassListDto(classDtos);
    }

    public ClassDto Get(int classId)
    {
        Class? classEntity = classRepository.GetById(classId);
        if(classEntity == null)
        {
            throw new ResourceNotFoundException($"Class with ID {classId} not found.");
        }

        ClassDto classDto = Class.ToDto(classEntity);

        return classDto;
    }

    public void DeleteClass(string name)
    {
        Class classToDelete = classRepository.GetByName(name);
        if(classToDelete != null)
        {
            if(classRepository.IsBeingUsed(name))
            {
                throw new BusinessException("Cannot delete a class that is being used by other class.");
            }
            classRepository.Delete(classToDelete.Id);
        }
        else
        {
            throw new ResourceNotFoundException("Class not found.");
        }
    }

    public void ModifyClass(string name, ClassDataDto newData)
    {
        Class? Class = classRepository.GetByName(name);

        if(Class != null && !classRepository.IsBeingUsed(Class.Name))
        {
            Class.Name = newData.Name;
            Class.IsAbstract = newData.IsAbstract;
            Class.IsSealed = newData.IsSealed;
            classRepository.Update(Class);

            return;
        }
        else if(Class == null)
        {
            throw new ResourceNotFoundException("Class not found.");
        }
        else
        {
            throw new BusinessException("Cannot modify a class that is being use by other class.");

        }
    }

        }
    }
}
