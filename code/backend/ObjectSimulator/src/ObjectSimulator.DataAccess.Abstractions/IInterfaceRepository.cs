using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IInterfaceRepository
{
    public void Add(Interface entity);
    public void Delete(Interface entity);
    public Interface? GetById(int id);
    public Interface? GetByName(string name);
    public bool IsBeingUsed(int id);
    public List<Interface> GetAll();
}
