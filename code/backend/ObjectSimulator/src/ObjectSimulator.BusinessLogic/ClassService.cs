using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic;

public class ClassService(IClassRepository classRepository, IMethodRepository methodRepository) : IClassService
{
    //ToDo: Remove this properties after merge
    public IClassRepository ClassRepository { get; } = classRepository;
    public IMethodRepository MethodRepository { get; } = methodRepository;
    
    public ClassListDto GetAllClasses()
    {
        throw new NotImplementedException();
    }
}
