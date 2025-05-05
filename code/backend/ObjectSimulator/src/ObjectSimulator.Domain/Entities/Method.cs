using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

public abstract class Method(
    string name,
    bool isAbstract,
    bool isSealed,
    SimulatedType? declaringType,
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

    public virtual SimulatedType ReturnType { get; init; } = returnType;
    public int ReturnTypeId { get; init; } = returnType.Id;

    public virtual Access AccessType { get; } = accessType;
    public int AccessTypeId { get; init; } = accessType.Id;
    
    public virtual SimulatedType? DeclaringType { get; } = declaringType;
    public int DeclaringTypeId { get; init; } = declaringType?.Id ?? 0;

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

    public static MethodDto ToDto(Method method)
    {
        return new MethodDto(
            method.Id,
            method.Name,
            method.IsAbstract,
            method.IsSealed,
            SimulatedType.ToDto(method.ReturnType),
            Access.ToDto(method.AccessType),
            method.Parameters.ConvertAll(Parameter.ToDto),
            method.LocalVariables.ConvertAll(LocalVariable.ToDto),
            method.InnerMethods.ConvertAll(InnerMethodLink.ToDto)
        );
    }
}
