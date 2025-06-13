namespace ObjectSimulator.Domain.Dtos;

public record AddParameterInstanceArgs()
{
    public string ParameterName { get; init; } = null!;
    public string InstanceTypeName { get; init; } = null!;

    public AddParameterInstanceArgs(string name, string instanceTypeName)
        : this()
    {
        ParameterName = name;
        InstanceTypeName = instanceTypeName;
    }
}
