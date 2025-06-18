using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface INamespaceRepository
{
    public Namespace? GetByName(string name);
    public void Add(Namespace @namespace);
}
