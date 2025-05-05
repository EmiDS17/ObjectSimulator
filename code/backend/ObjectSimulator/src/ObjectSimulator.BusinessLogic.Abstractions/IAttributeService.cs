using ObjectSimulator.BusinessLogic.Abstractions.DTOS;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IAttributeService
{
    public void CreateAttribute(string className, ClassAttributeDto attribute);
    public void DeleteAttribute(int attributeId);
    public void ModifyAttribute(ClassAttributeDto attribute);
    
}
