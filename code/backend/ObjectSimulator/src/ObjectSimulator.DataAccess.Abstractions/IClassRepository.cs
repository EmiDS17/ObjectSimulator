using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IClassRepository
{
    public void Add(Class simulatedClass);
    public bool Exists(string name);
    public bool IsFather(string name);
    
    public bool IsBeingUsed(string name);
    
    public Class GetByName(string name);
    public Class? GetById(int id);
    public List<Class> GetAll();
    public void Update(Class simulatedClass);
    public void Delete(int id);
    
    public Class GetByAttributeId(int attributeId);
    
}
