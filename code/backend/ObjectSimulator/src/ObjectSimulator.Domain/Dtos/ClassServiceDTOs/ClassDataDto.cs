namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

public record ClassDataDto
{
    public string? Name { get; set; } = null!;
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public ClassDataDto? BaseClass { get; set; } = null!;

    public ClassDataDto(string name, bool isAbstract = false, bool isSealed = false, ClassDataDto baseClass = null!)
    {
        Name = name;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = baseClass;

    }
}

