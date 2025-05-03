using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

public class SimulatedType(string name)
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = name;

    public virtual List<Method> Methods { get; init; } = [];

    public virtual void AddMethod(Method method)
    {
        CheckForDuplicateMethod(method);

        Methods.Add(method);
    }

    public void RemoveMethod(Method method)
    {
        if(!Methods.Remove(method))
        {
            throw new InvalidOperationException("Method not found.");
        }
    }

    public virtual IReadOnlyList<Method> GetMethods()
    {
        return Methods;
    }

    private void CheckForDuplicateMethod(Method method)
    {
        if(Methods.Contains(method))
        {
            throw new InvalidOperationException("Method with the same signature already exists.");
        }
    }

    public static SimulatedTypeDto ToDto(SimulatedType? simulatedType)
    {
        ArgumentNullException.ThrowIfNull(simulatedType);

        if(string.IsNullOrWhiteSpace(simulatedType.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(simulatedType.Name));
        }

        return new SimulatedTypeDto(
            simulatedType.Id,
            simulatedType.Name
        );
    }

    public static SimulatedType FromDto(SimulatedTypeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if(string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(dto.Name));
        }

        return new SimulatedType(dto.Name)
        {
            Id = dto.Id == null ? 0 : dto.Id.Value
        };
    }
}
