using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class ClassService(IClassRepository classRepository, IMethodRepository methodRepository)
    : IClassService
{
    //ToDo: Remove this properties after merge
    private IClassRepository ClassRepository { get; } = classRepository;
    private IMethodRepository MethodRepository { get; } = methodRepository;

    public ClassListDto GetAllClasses()
    {
        var classes = ClassRepository.GetAll();

        var classDtos = classes.Select(c => new ClassBasicInfoDto { ClassId = c.Id, ClassName = c.Name }).ToList();

        return new ClassListDto(classDtos);
    }

    public ClassDto GetClass(int classId)
    {
        var classEntity = ClassRepository.GetById(classId);
        if(classEntity == null)
        {
            throw new ArgumentException($"Class with ID {classId} not found.");
        }

        var classDto = Class.ToDto(classEntity);

        return classDto;
    }
}
