using System.ComponentModel.DataAnnotations.Schema;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public class Namespace() : IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    public string Name { get; set; } = null!;
    public virtual Namespace? Parent { get; set; }

    public virtual List<SimulatedType> SimulatedTypes { get; set; } = [];

    public Namespace(string name, Namespace? parent = null)
        : this()
    {
        Name = name;
        Parent = parent;
    }
    
    public void AddSimulatedType(SimulatedType simulatedType)
    {
        if (SimulatedTypes.Any(st => st.Name.Equals(simulatedType.Name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidResourceException($"A type with the name '{simulatedType.Name}' already exists in this namespace.");
        }

        SimulatedTypes.Add(simulatedType);
    }
    
    public static NamespaceDto ToDto(Namespace @namespace)
    {
        ArgumentNullException.ThrowIfNull(@namespace);

        return new NamespaceDto(@namespace.Id, @namespace.Name, @namespace.Parent is null ? null : ToDto(@namespace.Parent));
    }
}
