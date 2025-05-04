using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic;

public class ClassService(IClassRepository classRepository, IMethodRepository methodRepository) : IClassService
{
    //ToDo: Remove this properties after merge
    public IClassRepository ClassRepository { get; } = classRepository;
    public IMethodRepository MethodRepository { get; } = methodRepository;
}
