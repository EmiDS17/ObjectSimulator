using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class SimulatedTypeRepository(DbContext context) : ISimulatedTypeRepository
{
    public void Add(SimulatedType simulatedType)
    {
        context.Add(simulatedType);
        context.SaveChanges();
    }

    public SimulatedType? GetByName(string name)
    {
        return context
            .Set<SimulatedType>()
            .FirstOrDefault(s => s.Name == name);
    }

    public SimulatedType? GetById(int id)
    {
        return context
            .Set<SimulatedType>()
            .FirstOrDefault(s => s.Id == id);
    }
}
