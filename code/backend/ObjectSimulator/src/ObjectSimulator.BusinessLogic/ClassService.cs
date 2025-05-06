using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.ClassServiceDTOs;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class ClassService(
    IClassRepository classRepository,
    IClassBuilder classBuilder,
    IAccessTypeRepository accessTypeRepository,
    IMethodRepository methodRepository) : IClassService
{
    public Class CreateClass(ClassDataDto classData, List<ClassAttributeDto> attributes, List<ClassMethodDto> methods)
    {
        classBuilder.Reset();
        
        

        var baseClass = classRepository.GetById(classData.BaseClass);

        classBuilder.SetInitialValues(classData.Name!, classData.IsAbstract, classData.IsSealed, baseClass);

        foreach(var attribute in attributes)
        {
            
            classBuilder.AddAttribute(attribute.Name!, classRepository.GetByName(attribute.SimulatedType)!,
                accessTypeRepository.GetAccessById(attribute.AccessType)!);
        }

        foreach(var method in methods)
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

            var isValid = true;
            foreach(var inner in innerMethodLinks)
            {
                foreach(var local in inner.InnerMethod.LocalVariables)
                {
                    if(local.Name == inner.Source)
                    {
                        if(local.SimulatedType.GetPublicMethods().Contains(inner.InnerMethod)) {isValid = true;}
                    }
                    
                }

                foreach(var parameter in inner.InnerMethod.Parameters)
                {
                    if(parameter.Name == inner.Source)
                    {
                        if(parameter.SimulatedType.GetPublicMethods().Contains(inner.InnerMethod)) {isValid = true;}
                    }
                    
                }

                foreach(var attribute in classBuilder.GetClass().Attributes)
                {
                    if(attribute.Name == inner.Source)
                    {
                        if(attribute.SimulatedType.GetPublicMethods().Contains(inner.InnerMethod)) {
                            isValid = true;
                        }
                    }
                    
                }
                
                foreach(var met in classBuilder.GetClass().Methods)
                {
                        if(met.Id==inner.InnerMethodId) {isValid = true;}
                    
                }

                if(classBuilder.GetClass().GetPublicOrProtectedMethods().Contains(inner.InnerMethod))
                {
                    isValid= true;
                }
                

            }
            
            if(!isValid)
            {
                throw new ArgumentException($"Inner method {innerMethodLinks} is not valid.");
            }
            

            classBuilder.AddMethod(method.Name!, method.IsAbstract, method.IsSealed,
                classRepository.GetByName(method.SimulatedType)!, accessTypeRepository.GetAccessById(method.AccessType)!,
                parameters, localVariables, innerMethodLinks);
        }

        var retorno = classBuilder.GetClass();

        classRepository.Add(retorno);

        return retorno;
    }

    public ClassListDto GetAllClasses()
    {
        var classes = classRepository.GetAll();

        var classDtos = classes.Select(c => new ClassBasicInfoDto { ClassId = c.Id, ClassName = c.Name }).ToList();

        return new ClassListDto(classDtos);
    }

    public ClassDto GetClass(int classId)
    {
        var classEntity = classRepository.GetById(classId);
        if(classEntity == null)
        {
            throw new ArgumentException($"Class with ID {classId} not found.");
        }

        var classDto = Class.ToDto(classEntity);

        return classDto;
    }

    public void DeleteClass(int id)
    {
        var classToDelete = classRepository.GetById(id);
        if(classToDelete == null)
        {
            throw new NullReferenceException("Class not found.");
        }

        if(classRepository.IsBeingUsed(id))
        {
            throw new InvalidOperationException("Cannot delete a class that is being used by other class.");
        }

        classRepository.Delete(classToDelete);
    }

    public void ModifyClass(int id, ClassDataDto newData)
    {
        var classEntity = classRepository.GetById(id);
        if(classEntity == null)
        {
            throw new NullReferenceException("Class not found.");
        }

        if(classRepository.IsBeingUsed(id))
        {
            throw new InvalidOperationException("Cannot modify a class that is being use by other class.");
        }

        classEntity.Name = newData.Name ?? classEntity.Name;
        classEntity.IsAbstract = newData.IsAbstract;
        classEntity.IsSealed = newData.IsSealed;
        classRepository.Update(classEntity);
    }
}
