using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class SimulatedTypeRepository : ISimulatedTypeRepository
{
    private readonly DbContext _context;
    
    public SimulatedTypeRepository(DbContext context)
    {
        _context = context;
    }
    
    public void Add(SimulatedType simulatedType)
    {
        _context.Add(simulatedType);
        _context.SaveChanges();
    }

    public SimulatedType? GetByName(string name)
    {
        return _context
            .Set<SimulatedType>()
            .FirstOrDefault(s => s.Name == name);
    }
}
