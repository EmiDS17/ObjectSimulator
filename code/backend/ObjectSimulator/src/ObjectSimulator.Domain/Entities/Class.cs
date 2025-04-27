namespace ObjectSimulator.Domain.Entities;

public class Class : SimulatedType
{
    public bool IsAbstract { get; set; }

    public bool IsSealed { get; set; }

    public virtual Class? BaseClass { get; set; }

    public virtual List<SimulatedAttribute> Attributes { get; set; }

    public Class() : base("ClassName")
    {
        Attributes = [];
    }

    public Class(string name, bool isAbstract, bool isSealed, Class? baseClass,
        List<SimulatedAttribute>? attributes = null,
        List<Method>? methods = null) : base(name, methods)
    {
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = baseClass;
        Attributes = attributes ?? [];
        
        ValidateBaseClass();
    }

    public void AddAttribute(SimulatedAttribute simulatedAttribute)
    {
        Attributes.Add(simulatedAttribute);
    }
    
    private void ValidateBaseClass()
    {
        if (BaseClass is { IsSealed: true })
        {
            throw new InvalidOperationException("Cannot inherit from a sealed class.");
        }
    }
}
