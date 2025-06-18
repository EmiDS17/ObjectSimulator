using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IAttributeRepository
{
    void Add(SimulatedAttribute attribute);
    void Delete(SimulatedAttribute attribute);
    void Update(SimulatedAttribute attribute);
    SimulatedAttribute? GetById(int attributeId);
    List<SimulatedAttribute> GetAllPublicStaticAttributes();
    bool IsBeingUsed(int classId, string attributeName);
}
