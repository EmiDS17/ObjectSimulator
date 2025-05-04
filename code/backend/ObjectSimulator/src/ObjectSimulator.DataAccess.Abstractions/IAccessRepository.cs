using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IAccessRepository
{
    public Access? GetAccessByName(string name);
}
