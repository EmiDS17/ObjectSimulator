using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IClassRepository
{
    public void Add(Class simulatedClass);
    public bool IsBeingUsed(int id);
    public Class? GetByName(string name);
    public Class? GetById(int id);
    public List<SimulatedType> GetAll();
    public void Update(Class simulatedClass);
    public void Delete(Class simulatedClass);

    public Class? GetByAttributeId(int attributeId);
}
