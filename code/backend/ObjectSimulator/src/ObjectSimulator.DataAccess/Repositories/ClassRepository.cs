using System.Diagnostics.CodeAnalysis;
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

    public bool IsBeingUsed(int id)
    {
        var isBaseClass = context.Set<SimulatedType>().OfType<Class>()
            .Any(c => c.BaseClass != null && c.BaseClass.Id == id);

        var isAttributeType = context.Set<SimulatedAttribute>()
            .Any(a => a.ReferenceTypeId == id || a.InstanceTypeId == id);

        var isParameterType = context.Set<Parameter>()
            .Any(p => p.ReferenceTypeId == id);

        var isLocalVariableType = context.Set<LocalVariable>()
            .Any(lv => lv.ReferenceTypeId == id || lv.InstanceTypeId == id);

        var isMethodReturnType = context.Set<Method>()
            .Any(m => m.ReturnTypeId == id);

        var isAnyMethodBeingUsed = context.Set<InnerMethodLink>()
            .Any(iml => iml.InnerMethod.DeclaringTypeId == id);

        var isParameterInstanceType = context.Set<ParameterInstance>()
            .Any(p => p.InstanceTypeId == id);

        return isBaseClass || isAttributeType || isParameterType || isLocalVariableType || isMethodReturnType ||
               isAnyMethodBeingUsed || isParameterInstanceType;
    }

    public Class? GetByName(string name)
    {
        return context
            .Set<SimulatedType>().OfType<Class>()
            .FirstOrDefault(c => c.Name == name);
    }

    public Class? GetById(int id)
    {
        return context
            .Set<SimulatedType>().OfType<Class>()
            .FirstOrDefault(c => c.Id == id);
    }

    public List<Class> GetAll()
    {
        return context
            .Set<SimulatedType>().OfType<Class>()
            .ToList();
    }

    public void Update(Class simulatedClass)
    {
        context.Update(simulatedClass);
        context.SaveChanges();
    }

    [ExcludeFromCodeCoverage]
    public void Delete(Class simulatedClass)
    {
        foreach(var attribute in simulatedClass.Attributes)
        {
            context.Remove(attribute);
        }

        foreach(Method simulatedClassMethod in simulatedClass.Methods)
        {
            foreach(Parameter parameter in simulatedClassMethod.Parameters)
            {
                context.Remove(parameter);
            }

            foreach(InnerMethodLink innerMethodLink in simulatedClassMethod.InnerMethods)
            {
                context.Remove(innerMethodLink);
            }

            foreach(LocalVariable localVariable in simulatedClassMethod.LocalVariables)
            {
                context.Remove(localVariable);
            }

            context.Remove(simulatedClassMethod);
        }

        context.Remove(simulatedClass);
        context.SaveChanges();
    }

    public Class? GetByAttributeId(int attributeId)
    {
        return context.Set<SimulatedType>().OfType<Class>()
            .Include(c => c.Attributes)
            .FirstOrDefault(c => c.Attributes.Any(a => a.Id == attributeId));
    }
}
