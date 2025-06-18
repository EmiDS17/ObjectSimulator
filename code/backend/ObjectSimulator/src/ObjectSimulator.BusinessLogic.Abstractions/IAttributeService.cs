using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IAttributeService
{
    public void CreateAttribute(int classId, AddAttributeArgs attribute);
    public void DeleteAttribute(int attributeId);
    public void ModifyAttribute(AddAttributeArgs attribute);

}
