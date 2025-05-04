using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public abstract class Method(
    string name,
    bool isAbstract,
    bool isSealed,
    SimulatedType returnType,
    Access accessType,
    List<Parameter>? parameters,
    List<LocalVariable>? localVariables,
    List<InnerMethodLink>? innerMethods) : IEqualityComparer<Method>, IEquatable<Method>
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; } = name;

    public bool IsAbstract { get; } = isAbstract;

    public bool IsSealed { get; } = isSealed;

    public virtual SimulatedType ReturnType { get; init; } = returnType;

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

    public override bool Equals(object? obj)
    {
        return Equals(obj as Method);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Name);
    }

    public bool Equals(Method? x, Method? y)
    {
        return x?.Equals(y) ?? false;
    }

    public int GetHashCode([DisallowNull] Method obj)
    {
        return GetHashCode();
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

    public static CompositeMethod FromDto(MethodDto dto)
    {
        return new CompositeMethod(
            name: dto.Name,
            isAbstract: dto.IsAbstract,
            isSealed: dto.IsSealed,
            returnSimulatedType: SimulatedType.FromDto(dto.ReturnType),
            accessType: Access.FromDto(dto.AccessType),
            parameters: dto.Parameters.ConvertAll(Parameter.FromDto),
            localVariables: null,
            innerMethods: null
        );
    }
}
