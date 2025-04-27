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
        Methods.Add(method);
    }

    public virtual IReadOnlyList<Method> GetMethods()
    {
        throw new NotImplementedException();
    }
}
