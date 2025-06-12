using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class NamespaceRepository : INamespaceRepository
{
    private readonly DbContext _context;

    public NamespaceRepository(DbContext context)
    {
        _context = context;
    }

    public Namespace? GetByName(string name)
    {
        throw new NotImplementedException();
    }

    public void Add(Namespace @namespace)
    {
        throw new NotImplementedException();
    }
}
