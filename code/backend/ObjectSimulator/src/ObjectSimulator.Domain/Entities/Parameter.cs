using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Entities;

public class Parameter() : IEquatable<Parameter>
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; init; } = null!;

    public virtual SimulatedType SimulatedType { get; init; } = null!;

    public Parameter(string name, SimulatedType simulatedType) : this()
    {
        Name = name;
        SimulatedType = simulatedType;
    }

    public bool Equals(Parameter? other)
    {
        return other is not null && string.Equals(Name, other.Name, StringComparison.Ordinal);
    }
}
