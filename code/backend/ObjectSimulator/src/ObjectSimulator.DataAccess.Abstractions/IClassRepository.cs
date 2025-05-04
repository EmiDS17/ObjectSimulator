using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IClassRepository
{
    public List<Class> GetAll();
    public Class? GetById(int id);
    public void Update(Class classEntity);
}
