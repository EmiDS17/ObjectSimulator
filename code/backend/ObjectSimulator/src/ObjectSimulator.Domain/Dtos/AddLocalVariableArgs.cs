namespace ObjectSimulator.Domain.Dtos;

public record AddLocalVariableArgs()
{
    public string LocalVariableName { get; init; } = null!;
    public string ReferenceTypeName { get; init; } = null!;
    public string InstanceTypeName { get; init; } = null!;

    public AddLocalVariableArgs(string name, string referenceTypeName, string instanceTypeName)
        : this()
    {
        LocalVariableName = name;
        ReferenceTypeName = referenceTypeName;
        InstanceTypeName = instanceTypeName;
    }
}
