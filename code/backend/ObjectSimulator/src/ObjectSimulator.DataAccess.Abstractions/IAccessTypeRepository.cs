using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IAccessTypeRepository
{
    public Access? GetAccessById(int id);
    public Access? GetAccessByName(string name);
}
