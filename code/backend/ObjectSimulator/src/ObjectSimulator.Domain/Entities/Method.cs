using System.ComponentModel.DataAnnotations.Schema;

namespace ObjectSimulator.Domain.Entities;

public abstract class Method(
    string name,
    bool isAbstract,
    bool isSealed,
    SimulatedType returnType,
    Access accessType,
    List<Parameter>? parameters,
    List<LocalVariable>? localVariables,
    List<(string Source, Method Method)>? innerMethods) : IEquatable<Method>
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = name;

    public bool IsAbstract { get; set; } = isAbstract;

    public bool IsSealed { get; set; } = isSealed;

    public SimulatedType ReturnType { get; set; } = returnType;

    public Access AccessType { get; set; } = accessType;

    public List<Parameter> Parameters { get; set; } = parameters ?? [];

    public List<LocalVariable> LocalVariables { get; set; } = localVariables ?? [];

    public List<(string Source, Method Method)> InnerMethods { get; set; } = innerMethods ?? [];

    public abstract void AddInnerMethod((string Source, Method Method) innerMethod);

    public bool Equals(Method? other)
    {
        if(other is null) { return false; }

        if(!string.Equals(Name, other.Name, StringComparison.Ordinal)) { return false; }

        var count = Parameters.Count;
        if(count != other.Parameters.Count) { return false; }

        for(var i = 0; i < count; i++)
        {
            if(!string.Equals(Parameters[i].SimulatedType.Name, other.Parameters[i].SimulatedType.Name,
                   StringComparison.Ordinal)) { return false; }
        }

        return true;
    }
}
