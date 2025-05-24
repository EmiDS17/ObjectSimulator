using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class InterfaceRepository : IInterfaceRepository
{
    private readonly DbContext _context;

    public InterfaceRepository(DbContext context)
    {
        _context = context;
    }

    public void Add(Interface entity)
    {
        _context.Add(entity);
        _context.SaveChanges();
    }

    public void Delete(Interface entity)
    {
        throw new NotImplementedException();
    }
}
