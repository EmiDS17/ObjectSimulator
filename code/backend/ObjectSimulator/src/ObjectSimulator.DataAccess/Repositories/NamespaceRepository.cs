using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class NamespaceRepository(DbContext context) : INamespaceRepository
{
    public Namespace? GetByName(string name)
    {
        return context
            .Set<Namespace>()
            .FirstOrDefault(n => n.Name == name);
    }

    public void Add(Namespace @namespace)
    {
        context.Add(@namespace);
        context.SaveChanges();
    }
}
