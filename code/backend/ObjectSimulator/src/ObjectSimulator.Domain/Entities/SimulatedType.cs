using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Entities;

public class SimulatedType()
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public virtual List<Method> Methods { get; init; } = [];

    public SimulatedType(string name) : this()
    {
        Name = name;
    }

    public virtual void AddMethod(Method method)
    {
        CheckForDuplicateMethod(method);

        Methods.Add(method);
    }

    public void RemoveMethod(Method method)
    {
        if(!Methods.Remove(method))
        {
            throw new InvalidOperationException("Method not found.");
        }
    }

    public virtual IReadOnlyList<Method> GetPublicOrProtectedMethods()
    {
        return Methods
            .Where(m => m.AccessType.Name.Equals("public", StringComparison.OrdinalIgnoreCase) ||
                        m.AccessType.Name.Equals("protected", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public virtual IReadOnlyList<Method> GetPublicMethods()
    {
        return GetPublicOrProtectedMethods()
            .Where(m => m.AccessType.Name.Equals("public", StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void CheckForDuplicateMethod(Method method)
    {
        if(Methods.Contains(method))
        {
            throw new InvalidOperationException("Method with the same signature already exists.");
        }
    }
}
