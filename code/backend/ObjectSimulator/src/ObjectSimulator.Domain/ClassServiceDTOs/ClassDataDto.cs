using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.ClassServiceDTOs;

public record ClassDataDto
{
    public string? Name { get; set; } = null!;
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public int BaseClass { get; set; } = default!;

    public ClassDataDto(string name, bool isAbstract = false, bool isSealed = false, int baseClass = default!)
    {
        Name = name;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = baseClass;

    }
}

