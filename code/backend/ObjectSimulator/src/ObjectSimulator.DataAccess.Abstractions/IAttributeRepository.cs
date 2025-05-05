using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IAttributeRepository
{
    

    void Add(SimulatedAttribute attribute);
    
    void Delete(int attributeId);

    void Update(SimulatedAttribute attribute);
    
    
}
