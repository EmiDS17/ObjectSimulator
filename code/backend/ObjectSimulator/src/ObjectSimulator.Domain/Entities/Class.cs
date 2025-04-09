namespace ObjectSimulator.Domain.Entities;

public class Class(string name) : Type(name)
{
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public Class BaseClass { get; set; } = null!;
}
