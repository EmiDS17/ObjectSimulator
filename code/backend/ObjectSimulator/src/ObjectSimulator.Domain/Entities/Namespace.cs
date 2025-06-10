using System.ComponentModel.DataAnnotations.Schema;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public class Namespace() : IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    public string Name { get; set; } = null!;
    public virtual Namespace? Parent { get; set; }

    public Namespace(string name, Namespace? parent = null)
        : this()
    {
        Name = name;
        Parent = parent;
    }
}
