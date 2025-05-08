using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class MethodRepository(DbContext context) : IMethodRepository
{
    public Method? GetById(int id)
    {
        return context.Set<Method>()
            .FirstOrDefault(m => m.Id == id);
    }

    public void Update(Method method)
    {
        context.Update(method);
        context.SaveChanges();
    }

    [ExcludeFromCodeCoverage]
    public void Delete(Method method)
    {
        foreach(var parameter in method.Parameters)
        {
            context.Remove(parameter);
        }

        foreach(var lv in method.LocalVariables)
        {
            context.Remove(lv);
        }

        foreach(var innerMethod in method.InnerMethods)
        {
            context.Remove(innerMethod);
        }

        context.Remove(method);
        context.SaveChanges();
    }

    public bool CheckIfIsUsed(int id)
    {
        return context.Set<InnerMethodLink>()
            .Any(ml => ml.InnerMethodId == id);
    }
}
