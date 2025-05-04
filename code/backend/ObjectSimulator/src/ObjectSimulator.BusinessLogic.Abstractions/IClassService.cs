using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassService
{
    public ClassListDto GetAllClasses();
    
    public ClassDto GetClass(int classId);
}
