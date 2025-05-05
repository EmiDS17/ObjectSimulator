using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class ClassRepository(DbContext context) : IClassRepository
{
    public void Add(Class simulatedClass)
    {
        context.Add(simulatedClass);
        context.SaveChanges();
    }

    public bool Exists(string name)
    {
        throw new NotImplementedException();
    }

    public bool IsFather(string name)
    {
        throw new NotImplementedException();
    }

    public bool IsBeingUsed(string name)
    {
        throw new NotImplementedException();
    }

    public Class GetByName(string name)
    {
        throw new NotImplementedException();
    }

    public Class? GetById(int id)
    {
        throw new NotImplementedException();
    }

    public List<Class> GetAll()
    {
        throw new NotImplementedException();
    }

    public void Update(Class simulatedClass)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}
