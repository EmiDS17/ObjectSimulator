using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public class SimulatedAttribute() : IEquatable<SimulatedAttribute>, IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;
    
    public bool IsStatic { get; set; }

    public virtual SimulatedType ReferenceType { get; set; } = null!;
    public int ReferenceTypeId { get; set; }

    public virtual SimulatedType InstanceType { get; set; } = null!;
    public int InstanceTypeId { get; set; }

    public virtual Access AccessType { get; set; } = null!;
    public int AccessTypeId { get; set; }

    public SimulatedAttribute(string name, bool isStatic, Access accessType, SimulatedType referenceType,
        SimulatedType instanceType) : this()
    {
        ValidateInstanceCompatibility(referenceType, instanceType);

        Name = name;
        IsStatic = isStatic;
        AccessType = accessType;
        ReferenceType = referenceType;
        InstanceType = instanceType;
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

        return new AttributeDto(attribute.Id, (AccessDto)attribute.Id, attribute.Name, attribute.IsStatic,
            SimulatedType.ToDto(attribute.ReferenceType), SimulatedType.ToDto(attribute.InstanceType)
        );
    }

    private static void ValidateInstanceCompatibility(SimulatedType referenceType, SimulatedType instanceType)
    {
        if(!instanceType.CanBeInstantiatedBy(referenceType))
        {
            throw new BusinessException(
                $"The instance type '{instanceType.Name}' cannot be instantiated by the reference type '{referenceType.Name}'.");
        }
    }
}
