namespace ObjectSimulator.Domain.Dtos;

public record AddAttributeArgs
{
    public int Id { get; set; } = default!;
    public string Name { get; set; } = null!;
    public bool IsStatic { get; set; }
    public int AccessType { get; set; } = default!;
    public string ReferenceType { get; set; } = null!;

    public string InstanceType { get; set; } = null!;

    public AddAttributeArgs(string name, bool isStatic, string referenceType, string instanceType, int accessType,
        int id = default!)
    {
        Id = id;
        Name = name;
        IsStatic = isStatic;
        AccessType = accessType;
        ReferenceType = referenceType;
        InstanceType = instanceType;
    }
}
