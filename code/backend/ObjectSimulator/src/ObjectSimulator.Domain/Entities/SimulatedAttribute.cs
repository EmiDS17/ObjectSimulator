using System.ComponentModel.DataAnnotations.Schema;

namespace ObjectSimulator.Domain.Entities;

public class SimulatedAttribute() : IEquatable<SimulatedAttribute>
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public SimulatedType SimulatedType { get; set; } = null!;

    public Access AccessType { get; set; } = null!;

    public SimulatedAttribute(string name, SimulatedType simulatedType, Access accessType) : this()
    {
        Name = name;
        SimulatedType = simulatedType;
        AccessType = accessType;
    }

    public bool Equals(SimulatedAttribute? other)
    {
        if(other is null) { return false; }

        if(!string.Equals(Name, other.Name, StringComparison.Ordinal)) { return false; }

        throw new NotImplementedException();
    }
}
