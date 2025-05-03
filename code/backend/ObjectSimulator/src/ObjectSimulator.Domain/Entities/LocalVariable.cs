using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public class LocalVariable() : IEqualityComparer<LocalVariable>, IEquatable<LocalVariable>
{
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

    public override bool Equals(object? obj)
    {
        return Equals(obj as LocalVariable);
    }

    public bool Equals(LocalVariable? x, LocalVariable? y)
    {
        return x?.Equals(y) ?? false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name);
    }

    public int GetHashCode([DisallowNull] LocalVariable obj)
    {
        return GetHashCode();
    }

    public static LocalVariableDto ToDto(LocalVariable localVariable)
    {
        ArgumentNullException.ThrowIfNull(localVariable);

        if(string.IsNullOrWhiteSpace(localVariable.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(localVariable));
        }
        return new LocalVariableDto(localVariable.Id, localVariable.Name, SimulatedType.ToDto(localVariable.SimulatedType));
    }

    public static LocalVariable FromDto(LocalVariableDto localVariableDto)
    {
        ArgumentNullException.ThrowIfNull(localVariableDto);

        if(string.IsNullOrWhiteSpace(localVariableDto.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(localVariableDto));
        }

        return new LocalVariable(localVariableDto.Name, SimulatedType.FromDto(localVariableDto.SimulatedType));
    }
}
