using ObjectSimulator.BusinessLogic.Abstractions.DTOS;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic;

public class AttributeService
{
    private readonly IAttributeRepository _attributeRepository;
    private readonly IClassRepository _classRepository;
    private readonly IAccessTypeRepository _accessTypeRepository;
    
    public AttributeService(IAttributeRepository attributeRepository, IClassRepository classRepository, IAccessTypeRepository accessTypeRepository)
    {
        _attributeRepository = attributeRepository;
        _classRepository = classRepository;
        _accessTypeRepository = accessTypeRepository;
    }
    
    public void CreateAttribute(string className, ClassAttributeDto attribute)
    {
        throw new NotImplementedException();
    }
}
