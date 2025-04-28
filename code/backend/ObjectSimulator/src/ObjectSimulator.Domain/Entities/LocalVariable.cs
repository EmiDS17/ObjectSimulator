using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Entities;

public class LocalVariable() : IEquatable<LocalVariable>
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public virtual SimulatedType SimulatedType { get; set; } = null!;

    public LocalVariable(string name, SimulatedType simulatedType) : this()
    {
        Name = name;
        SimulatedType = simulatedType;
    }

    public bool Equals(LocalVariable? other)
    {
        return other is not null && string.Equals(Name, other.Name, StringComparison.Ordinal);
    }
}
