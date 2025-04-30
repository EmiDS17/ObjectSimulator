using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Entities;

public abstract class Method(
    string name,
    bool isAbstract,
    bool isSealed,
    SimulatedType returnType,
    Access accessType,
    List<Parameter>? parameters,
    List<LocalVariable>? localVariables,
    List<InnerMethodLink>? innerMethods) : IEquatable<Method>
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; } = name;

    public bool IsAbstract { get; } = isAbstract;

    public bool IsSealed { get; } = isSealed;

    public virtual SimulatedType ReturnType { get; set; } = returnType;

    public virtual Access AccessType { get; } = accessType;

    public virtual List<Parameter> Parameters { get; } = parameters ?? [];

    public virtual List<LocalVariable> LocalVariables { get; } = localVariables ?? [];

    public virtual List<InnerMethodLink> InnerMethods { get; } = innerMethods ?? [];

    public abstract void AddInnerMethod(string source, Method innerMethod);
    public abstract void AddParameter(Parameter parameter);
    public abstract void AddLocalVariable(LocalVariable localVariable);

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
