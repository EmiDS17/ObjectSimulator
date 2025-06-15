using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public class Parameter() : IEquatable<Parameter>, IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; init; } = null!;

    public virtual SimulatedType ReferenceType { get; init; } = null!;
    public int ReferenceTypeId { get; init; }

    public Parameter(string name, SimulatedType referenceType) : this()
    {
        Name = name;
        ReferenceType = referenceType;
        ReferenceTypeId = referenceType.Id;
    }

    public bool Equals(Parameter? other)
    {
        if(other is null)
        {
            return false;
        }

        return Id == other.Id && string.Equals(Name, other.Name, StringComparison.Ordinal);
    }

    public static ParameterDto ToDto(Parameter parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        if(string.IsNullOrWhiteSpace(parameter.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(parameter));
        }

        return new ParameterDto(parameter.Id, parameter.Name, SimulatedType.ToDto(parameter.ReferenceType));
    }
}
