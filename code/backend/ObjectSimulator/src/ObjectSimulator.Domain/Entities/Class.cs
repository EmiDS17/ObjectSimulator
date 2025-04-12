namespace ObjectSimulator.Domain.Entities;

public class Class()
{
    public bool IsAbstract { get; set; }

    public bool IsSealed { get; set; }

    public Class BaseClass { get; set; } = null!;

    public List<SimulatedAttribute> Attributes { get; set; } = null!;

    public List<Method> Methods { get; set; } = null!;

    public Class(bool isAbstract, bool isSealed, Class baseClass, List<SimulatedAttribute>? attributes, List<Method>? methods) : this()
    {
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = baseClass;
        Attributes = attributes ?? [];
        Methods = methods ?? [];
    }
}
