using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class AccessTypeRepository(DbContext context) : IAccessTypeRepository
{
    public Access? GetAccessById(int id)
    {
        return context.Set<Access>()
            .FirstOrDefault(a => a.Id == id);
    }

    public Access? GetAccessByName(string name)
    {
        return context.Set<Access>()
            .FirstOrDefault(a => a.Name == name);
    }
}
