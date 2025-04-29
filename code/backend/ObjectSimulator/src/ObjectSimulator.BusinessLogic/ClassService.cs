using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.BusinessLogic.Abstractions.DTOS;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class ClassService : IClassService
{
    private readonly IClassRepository _classRepository;
    private readonly IClassBuilder _classBuilder;
    
    public ClassService(IClassRepository classRepository, IClassBuilder classBuilder)
    {
        _classRepository = classRepository;
        _classBuilder = classBuilder;
    }
    
    public Class CreateClass(ClassDataDto classData, List<ClassAttributeDto> attributes, List<ClassMethodDto> methods)
    {
        throw new NotImplementedException();
    }
}
