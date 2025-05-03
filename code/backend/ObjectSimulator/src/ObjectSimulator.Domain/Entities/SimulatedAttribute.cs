using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

public class SimulatedAttribute() : IEqualityComparer<SimulatedAttribute>, IEquatable<SimulatedAttribute>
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

    public override bool Equals(object? obj)
    {
        return Equals(obj as SimulatedAttribute);
    }

    public bool Equals(SimulatedAttribute? x, SimulatedAttribute? y)
    {
        return x?.Equals(y) ?? false;
    }

    public int GetHashCode([DisallowNull] SimulatedAttribute obj)
    {
        return GetHashCode();
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name);
    }

    public static AttributeDto ToDto(SimulatedAttribute attribute)
    {
        ArgumentNullException.ThrowIfNull(attribute);

        if(string.IsNullOrWhiteSpace(attribute.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(attribute));
        }

        return new AttributeDto(attribute.Id, (AccessDto)attribute.Id, attribute.Name, SimulatedType.ToDto(attribute.SimulatedType)
        );
    }

    public static SimulatedAttribute FromDto(AttributeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        return new SimulatedAttribute(dto.Name, SimulatedType.FromDto(dto.SimulatedType), Access.FromDto(dto.AccessType))
        {
            Id = dto?.Id == null ? 0 : (int)dto.Id
        };
    }
}
