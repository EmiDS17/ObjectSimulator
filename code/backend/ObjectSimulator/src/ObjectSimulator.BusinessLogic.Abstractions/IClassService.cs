using ObjectSimulator.BusinessLogic.Abstractions.DTOS;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassService
{
    public Class CreateClass(
        ClassDataDto classData,
        List<ClassAttributeDto> attributes,
        List<ClassMethodDto> methods
    );
    
    public void DeleteClass(string Name);
    
    public void ModifyClass(
        string name,
        ClassDataDto newData
    );
    
    public ClassListDto GetAllClasses();

    public ClassDto GetClass(int classId);
    

}
