using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class AccessTypeRepository : IAccessTypeRepository
{
    private readonly DbContext _context;

    public AccessTypeRepository(DbContext context)
    {
        _context = context;
    }

    public Access? GetAccessById(int id)
    {
        return _context.Set<Access>()
            .FirstOrDefault(a => a.Id == id);
    }

    public Access? GetAccessByName(string name)
    {
        return _context.Set<Access>()
            .FirstOrDefault(a => a.Name == name);
    }
}
