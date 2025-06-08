namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

public record AddClassInitialDataArgs
{
    public string? Name { get; set; }
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public string? BaseClass { get; set; }

    public AddClassInitialDataArgs(string name, bool isAbstract = false, bool isSealed = false, string? baseClass = null)
    {
        Name = name;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = baseClass;
    }
}

