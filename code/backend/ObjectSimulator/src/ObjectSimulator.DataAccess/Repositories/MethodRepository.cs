using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class MethodRepository : IMethodRepository
{
    private readonly DbContext _context;

    public MethodRepository(DbContext context)
    {
        _context = context;
    }

    public Method? GetById(int id)
    {
        throw new NotImplementedException();
    }

    public void Update(Method method)
    {
        throw new NotImplementedException();
    }

    public bool CheckIfIsUsed(int id)
    {
        throw new NotImplementedException();
    }
}
