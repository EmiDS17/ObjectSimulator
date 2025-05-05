using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IAttributeRepository
{
    
    void Exists(int id);
    void Add(SimulatedAttribute attribute);
    
    void Delete(int attributeId);

    void Update(SimulatedAttribute attribute);
    
    SimulatedAttribute? GetById(int attributeId);
    
    
}
