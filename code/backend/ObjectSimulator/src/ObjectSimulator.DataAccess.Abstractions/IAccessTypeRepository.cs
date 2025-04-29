using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IAccessTypeRepository
{
    public Access GetAccessType(int id);
}
