using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class InterfaceRepository(DbContext context) : IInterfaceRepository
{
    public void Add(Interface entity)
    {
        context.Add(entity);
        context.SaveChanges();
    }

    public void Delete(Interface entity)
    {
        context.Remove(entity);
        context.SaveChanges();
    }

    public Interface? GetById(int id)
    {
        return context
            .Set<SimulatedType>().OfType<Interface>()
            .FirstOrDefault(x => x.Id == id);
    }

    public Interface? GetByName(string name)
    {
        return context
            .Set<SimulatedType>().OfType<Interface>()
            .FirstOrDefault(x => x.Name == name);
    }

    public bool IsBeingUsed(int id)
    {
        return context.Set<SimulatedAttribute>()
            .Any(a => a.ReferenceTypeId == id);
    }
}
