using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassService
{
    public ClassDto CreateClass(ClassDto classDto);

    public Class CreateClass(
        ClassDataDto classData,
        List<ClassAttributeDto> attributes,
        List<ClassMethodDto> methods
    );

    public void DeleteClass(int id);

    public void ModifyClass(
        int id,
        ClassDataDto newData
    );

    public ClassListDto GetAllClasses();

    public ClassDto GetClass(int classId);

    public ExecutedMethodResultDto ExecuteMethod(int referenceId, ExecuteMethodDto args);

    public void ImplementInterface(int classId, ImplementInterfaceArgs args);
}
