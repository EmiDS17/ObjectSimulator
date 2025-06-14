namespace ObjectSimulator.Domain.Dtos;

public record AddParameterArgs()
{
    public string ParameterName { get; init; } = null!;
    public string ReferenceTypeName { get; init; } = null!;

    public AddParameterArgs(string name, string referenceTypeName)
        : this()
    {
        ParameterName = name;
        ReferenceTypeName = referenceTypeName;
    }
}
