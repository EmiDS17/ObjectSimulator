namespace ObjectSimulator.Domain.ViewModels;

public record AddParameterArgs()
{
    public int MethodId { get; init; }
    public string ParameterName { get; init; } = null!;
    public string SimulatedTypeName { get; init; } = null!;

    public AddParameterArgs(int methodId, string name, string simulatedTypeName)
        : this()
    {
        MethodId = methodId;
        ParameterName = name;
        SimulatedTypeName = simulatedTypeName;
    }
}
