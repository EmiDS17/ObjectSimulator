namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

public record ClassAttributeDto
{
    public int Id { get; set; } = default!;
    public string Name { get; set; } = null!;
    public int AccessType { get; set; } = default!;
    public string ReferenceType { get; set; } = null!;

    public string InstanceType { get; set; } = null!;

    public ClassAttributeDto(string name, string referenceType, string instanceType, int accessType, int id = default!)
    {
        Id = id;
        Name = name;
        AccessType = accessType;
        ReferenceType = referenceType;
        InstanceType = instanceType;
    }
}
