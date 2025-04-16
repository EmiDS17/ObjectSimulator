using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Entities;

public class SimulatedAttribute() : IEquatable<SimulatedAttribute>
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public virtual SimulatedType SimulatedType { get; set; } = null!;

    public virtual Access AccessType { get; set; } = null!;

    public SimulatedAttribute(string name, SimulatedType simulatedType, Access accessType) : this()
    {
        Name = name;
        SimulatedType = simulatedType;
        AccessType = accessType;
    }

    public bool Equals(SimulatedAttribute? other)
    {
        return other is not null && string.Equals(Name, other.Name, StringComparison.Ordinal);
    }
}
