using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.ClassServiceDTOs;

public record ClassDataDto
{
    public string? Name { get; set; } = null!;
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public Class? BaseClass { get; set; } = null!;

    public ClassDataDto(string name, bool isAbstract = false, bool isSealed = false, Class baseClass = null!)
    {
        Name = name;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = baseClass;

    }
}

