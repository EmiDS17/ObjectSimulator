using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class AttributeRepository(DbContext context) : IAttributeRepository
{
    public void Add(SimulatedAttribute attribute)
    {
        context.Add(attribute);
        context.SaveChanges();
    }

    public void Delete(SimulatedAttribute attribute)
    {
        context.Remove(attribute);
        context.SaveChanges();
    }

    public void Update(SimulatedAttribute attribute)
    {
        context.Update(attribute);
        context.SaveChanges();
    }

    public SimulatedAttribute? GetById(int attributeId)
    {
        return context.Set<SimulatedAttribute>()
            .FirstOrDefault(a => a.Id == attributeId);
    }

    public List<SimulatedAttribute> GetAllPublicStaticAttributes()
    {
        return context.Set<SimulatedAttribute>()
            .Where(a => a.AccessType.Name == "public" && a.IsStatic)
            .ToList();
    }

    public bool IsBeingUsed(int classId, string attributeName)
    {
        var attributeClass = context.Set<SimulatedType>()
            .OfType<Class>()
            .FirstOrDefault(c => c.Id == classId && c.Attributes.Any(a => a.Name == attributeName));

        var isUsedInSameClass = attributeClass?.Methods.Any(m => m.InnerMethods.Any(im => im.Source == attributeName)) ?? false;

        var isStatic = attributeClass?.Attributes.Any(a => a.Name == attributeName && a.IsStatic) ?? false;
        var staticSource = $"{attributeClass?.Name}.{attributeName}";

        var isUsedInOtherClasses = context.Set<InnerMethodLink>()
            .Any(iml => iml.Source == staticSource) && isStatic;

        return isUsedInSameClass || isUsedInOtherClasses;
    }
}
