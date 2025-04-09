using System.ComponentModel.DataAnnotations.Schema;

namespace ObjectSimulator.Domain.Entities;

public abstract class Method
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public bool IsAbstract { get; set; } = false;

    public bool IsSealed { get; set; } = false;

    public Type ReturnType { get; set; } = null!;

    public Access AccessType { get; set; } = null!;

    public List<Parameter> Parameters { get; set; } = [];

    public List<LocalVariable> LocalVariables { get; set; } = [];

    public List<(string Source, Method Method)> InnerMethods { get; set; } = [];
}
