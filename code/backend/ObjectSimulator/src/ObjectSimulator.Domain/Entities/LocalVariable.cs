using System.ComponentModel.DataAnnotations.Schema;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public class LocalVariable() : IEquatable<LocalVariable>, IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public virtual SimulatedType ReferenceType { get; set; } = null!;
    public int ReferenceTypeId { get; set; }

    public virtual SimulatedType InstanceType { get; set; } = null!;
    public int InstanceTypeId { get; set; }

    public LocalVariable(string name, SimulatedType referenceType, SimulatedType instanceType) : this()
    {
        ValidateInstanceCompatibility(referenceType, instanceType);

        Name = name;
        ReferenceType = referenceType;
        ReferenceTypeId = referenceType.Id;
        InstanceType = instanceType;
        InstanceTypeId = instanceType.Id;
    }

    public bool Equals(LocalVariable? other)
    {
        return other is not null && string.Equals(Name, other.Name, StringComparison.Ordinal);
    }

    public static LocalVariableDto ToDto(LocalVariable localVariable)
    {
        ArgumentNullException.ThrowIfNull(localVariable);

        if(string.IsNullOrWhiteSpace(localVariable.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(localVariable));
        }

        return new LocalVariableDto(localVariable.Id, localVariable.Name,
            SimulatedType.ToDto(localVariable.ReferenceType), SimulatedType.ToDto(localVariable.InstanceType));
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
