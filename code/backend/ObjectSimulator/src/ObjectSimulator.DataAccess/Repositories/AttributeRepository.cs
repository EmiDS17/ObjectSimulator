using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class AttributeRepository : IAttributeRepository
{
    private readonly DbContext _context;

    public AttributeRepository(DbContext context)
    {
        _context = context;
    }

    public void Add(SimulatedAttribute attribute)
    {
        _context.Add(attribute);
        _context.SaveChanges();
    }

    public void Delete(SimulatedAttribute attribute)
    {
        _context.Remove(attribute);
        _context.SaveChanges();
    }

    public void Update(SimulatedAttribute attribute)
    {
        _context.Update(attribute);
        _context.SaveChanges();
    }

    public SimulatedAttribute? GetById(int attributeId)
    {
        return _context.Set<SimulatedAttribute>()
            .FirstOrDefault(a => a.Id == attributeId);
    }
}
