using System.ComponentModel.DataAnnotations.Schema;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public class SimulatedType() : IIdentifiable, IEquatable<SimulatedType>
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;
    
    public int NamespaceId { get; set; }
    public Namespace Namespace { get; set; } = null!;

    public virtual List<Method> Methods { get; init; } = [];

    public SimulatedType(string name, Namespace @namespace)
        : this()
    {
        Name = name;
        Namespace = @namespace;
    }

    public virtual bool CanBeInstantiatedBy(SimulatedType referenceType)
    {
        return referenceType.CanInstantiate(this);
    }

    protected virtual bool CanInstantiate(SimulatedType objectType) => Equals(objectType);
    protected internal virtual bool CanInstantiate(Class objectType) => false;

    protected internal bool CanInstantiate(Interface objectType) =>
        throw new BusinessException("Interfaces cannot be instantiated.");

    public virtual void AddMethod(Method method)
    {
        CheckForDuplicateMethod(method);

        method.DeclaringType = this;
        Methods.Add(method);
    }

    public void RemoveMethod(Method method)
    {
        if(!Methods.Remove(method))
        {
            throw new ResourceNotFoundException("Method not found.");
        }
    }

    public virtual IReadOnlyList<Method> GetPublicOrProtectedMethods()
    {
        return Methods
            .Where(m => m.AccessType.Name.Equals("public", StringComparison.OrdinalIgnoreCase) ||
                        m.AccessType.Name.Equals("protected", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public virtual IReadOnlyList<Method> GetPublicMethods()
    {
        return GetPublicOrProtectedMethods()
            .Where(m => m.AccessType.Name.Equals("public", StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void CheckForDuplicateMethod(Method method)
    {
        if(Methods.Contains(method))
        {
            throw new InvalidResourceException("Method with the same signature already exists.");
        }
    }

    public bool Equals(SimulatedType? other)
    {
        return other is not null && string.Equals(Name, other.Name);
    }

    public static SimulatedTypeDto ToDto(SimulatedType? simulatedType)
    {
        ArgumentNullException.ThrowIfNull(simulatedType);

        if(string.IsNullOrWhiteSpace(simulatedType.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(simulatedType));
        }

        return new SimulatedTypeDto(
            simulatedType.Id,
            simulatedType.Name
        );
    }

    public static SimulatedType FromDto(SimulatedTypeDto simulatedTypeDto)
    {
        ArgumentNullException.ThrowIfNull(simulatedTypeDto);
        if(string.IsNullOrWhiteSpace(simulatedTypeDto.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(simulatedTypeDto));
        }

        return simulatedTypeDto.Id == null
            ? new SimulatedType(simulatedTypeDto.Name)
            : new SimulatedType(simulatedTypeDto.Name) { Id = simulatedTypeDto.Id.Value };
    }
}
