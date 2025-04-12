using System.ComponentModel.DataAnnotations.Schema;

namespace ObjectSimulator.Domain.Entities;

public class Parameter() : IEquatable<Parameter>
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public SimulatedType SimulatedType { get; set; } = null!;

    public Parameter(string name, SimulatedType simulatedType) : this()
    {
        Name = name;
        SimulatedType = simulatedType;
    }

    public bool Equals(Parameter? other)
    {
        if(other is null) { return false; }

        if(!string.Equals(Name, other.Name, StringComparison.Ordinal)) { return false; }

        throw new NotImplementedException();
    }
}
