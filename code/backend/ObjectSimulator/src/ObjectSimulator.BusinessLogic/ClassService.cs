using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic;

public class ClassService : IClassService
{
    private readonly IMethodRepository _methodRepository;
    private readonly IClassRepository _classRepository;
    
    public ClassService(IClassRepository classRepository, IMethodRepository methodRepository)
    {
        _methodRepository = methodRepository;
        _classRepository = classRepository;
    }
    
    public void RemoveMethod(int classId, int methodId)
    {
        throw new NotImplementedException();
    }
}
