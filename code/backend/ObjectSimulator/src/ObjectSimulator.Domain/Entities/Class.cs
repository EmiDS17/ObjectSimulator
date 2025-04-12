namespace ObjectSimulator.Domain.Entities;

public class Class : SimulatedType
{
    public bool IsAbstract { get; set; }

    public bool IsSealed { get; set; }

    public Class? BaseClass { get; set; }

    public List<SimulatedAttribute> Attributes { get; }

    public List<Method> Methods { get; }

    public Class() : base("ClassName")
    {
        Attributes = [];
        Methods = [];
    }

    public Class(string name, bool isAbstract, bool isSealed, Class? baseClass, List<SimulatedAttribute>? attributes = null,
        List<Method>? methods = null) : base(name)
    {
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = baseClass;
        Attributes = attributes ?? [];
        Methods = methods ?? [];
    }

    public void AddAttribute(SimulatedAttribute simulatedAttribute)
    {
        Attributes.Add(simulatedAttribute);
    }

    public void AddMethod(Method method)
    {
        Methods.Add(method);
    }
}
