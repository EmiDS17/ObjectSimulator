using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public class Parameter() : IEqualityComparer<Parameter>, IEquatable<Parameter>
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string? Name { get; set; }

    public virtual SimulatedType? SimulatedType { get; set; }

    public Parameter(string name, SimulatedType simulatedType) : this()
    {
        Name = name;
        SimulatedType = simulatedType;
    }

    public bool Equals(Parameter? other)
    {
        if(other is null)
        {
            return false;
        }

        return Id == other.Id && string.Equals(Name, other.Name, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Parameter);
    }

    public bool Equals(Parameter? x, Parameter? y)
    {
        return x?.Equals(y) ?? false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name);
    }

    public int GetHashCode([DisallowNull] Parameter obj)
    {
        return GetHashCode();
    }

    public static ParameterDto ToDto(Parameter parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        if(string.IsNullOrWhiteSpace(parameter.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(parameter));
        }

        return new ParameterDto(parameter.Id, parameter.Name, SimulatedType.ToDto(parameter.SimulatedType));
    }

    public static Parameter FromDto(ParameterDto parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        if(string.IsNullOrWhiteSpace(parameter.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(parameter));
        }

        return new Parameter(parameter.Name, SimulatedType.FromDto(parameter.SimulatedType));
    }
}
