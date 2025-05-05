using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public class SimulatedAttribute() : IEquatable<SimulatedAttribute>, IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public virtual SimulatedType SimulatedType { get; set; } = null!;
    public int SimulatedTypeId { get; set; }

    public virtual Access AccessType { get; set; } = null!;
    public int AccessTypeId { get; set; }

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

    public static AttributeDto ToDto(SimulatedAttribute attribute)
    {
        ArgumentNullException.ThrowIfNull(attribute);

        if(string.IsNullOrWhiteSpace(attribute.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(attribute));
        }

        return new AttributeDto(attribute.Id, (AccessDto)attribute.Id, attribute.Name,
            SimulatedType.ToDto(attribute.SimulatedType)
        );
    }
}
