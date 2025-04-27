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

    public SimulatedType(string name, List<Method>? methods = null) : this()
    {
        Name = name;
        Methods = methods ?? [];
    }

    public virtual void AddMethod(Method method)
    {
        CheckForDuplicateMethod(method);

        Methods.Add(method);
    }

    public void RemoveMethod(Method method)
    {
        if(!Methods.Contains(method))
        {
            throw new InvalidOperationException("Method not found.");
        }

        Methods.Remove(method);
    }

    public virtual IReadOnlyList<Method> GetMethods()
    {
        return Methods;
    }

    private void CheckForDuplicateMethod(Method method)
    {
        if(Methods.Contains(method))
        {
            throw new InvalidOperationException("Method with the same signature already exists.");
        }
    }
}
