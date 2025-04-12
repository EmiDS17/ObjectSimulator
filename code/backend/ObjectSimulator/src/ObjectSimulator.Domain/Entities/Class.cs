using System.ComponentModel.DataAnnotations.Schema;

namespace ObjectSimulator.Domain.Entities;

public class Class()
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsAbstract { get; set; }

    public bool IsSealed { get; set; }

    public Class? BaseClass { get; set; }

    public List<SimulatedAttribute> Attributes { get; set; } = null!;

    public List<Method> Methods { get; set; } = null!;

    public Class(string name, bool isAbstract, bool isSealed, Class? baseClass, List<SimulatedAttribute>? attributes = null,
        List<Method>? methods = null) : this()
    {
        Name = name;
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
        throw new NotImplementedException();
    }
}
