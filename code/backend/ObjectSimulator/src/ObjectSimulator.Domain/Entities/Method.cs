using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public abstract class Method() : IEquatable<Method>, IIdentifiable
{
    [ExcludeFromCodeCoverage]
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Name { get; set; } = null!;

    public bool IsAbstract { get; set; }

    public bool IsSealed { get; set; }

    public bool IsStatic { get; set; }

    public bool IsVirtual { get; set; }

    public bool IsOverride { get; set; }

    public virtual SimulatedType ReturnType { get; set; } = null!;
    public int ReturnTypeId { get; set; }

    public virtual Access AccessType { get; set; } = null!;
    public int AccessTypeId { get; set; }

    public virtual SimulatedType? DeclaringType { get; set; }
    public int DeclaringTypeId { get; set; }

    public virtual List<Parameter> Parameters { get; set; } = null!;

    public virtual List<LocalVariable> LocalVariables { get; set; } = null!;

    public virtual List<InnerMethodLink> InnerMethods { get; set; } = null!;

    protected Method(string name, bool isAbstract, bool isSealed, bool isStatic, bool isVirtual, bool isOverride, SimulatedType? declaringType,
        SimulatedType returnType, Access accessType, List<Parameter>? parameters = null,
        List<LocalVariable>? localVariables = null, List<InnerMethodLink>? innerMethods = null)
        : this()
    {
        Name = name;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        IsStatic = isStatic;
        IsVirtual = isVirtual;
        IsOverride = isOverride;
        DeclaringType = declaringType;
        DeclaringTypeId = declaringType?.Id ?? 0;
        ReturnType = returnType;
        ReturnTypeId = returnType.Id;
        AccessType = accessType;
        AccessTypeId = accessType.Id;
        Parameters = parameters ?? [];
        LocalVariables = localVariables ?? [];
        InnerMethods = innerMethods ?? [];
    }

    public abstract void AddInnerMethod(string source, Method innerMethod, List<ParameterInstance> parameterInstances);
    public abstract void AddParameter(Parameter parameter);
    public abstract void AddLocalVariable(LocalVariable localVariable);
    public abstract string Execute(List<ParameterInstance> parameterInstances, List<int>? callStack = null,
        int indentationLevel = 0);

    public bool Equals(Method? other)
    {
        if(other is null) { return false; }

        if(!string.Equals(Name, other.Name, StringComparison.Ordinal)) { return false; }

        var count = Parameters.Count;
        if(count != other.Parameters.Count) { return false; }

        for(var i = 0; i < count; i++)
        {
            if(!string.Equals(Parameters[i].ReferenceType.Name, other.Parameters[i].ReferenceType.Name,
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
            method.IsStatic,
            method.IsVirtual,
            method.IsOverride,
            SimulatedType.ToDto(method.ReturnType),
            Access.ToDto(method.AccessType),
            method.Parameters.ConvertAll(Parameter.ToDto),
            method.LocalVariables.ConvertAll(LocalVariable.ToDto),
            method.InnerMethods.ConvertAll(InnerMethodLink.ToDto)
        );
    }
}
