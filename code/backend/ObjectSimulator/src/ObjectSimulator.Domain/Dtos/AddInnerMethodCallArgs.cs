namespace ObjectSimulator.Domain.Dtos;

public record AddInnerMethodCallArgs()
{
    public int InnerMethodId { get; init; }
    public string CallerName { get; init; } = null!;

    public List<AddParameterInstanceArgs> ParameterInstances { get; init; } = null!;

    public AddInnerMethodCallArgs(int innerMethodId, string callerName,
        List<AddParameterInstanceArgs> parameterInstances)
        : this()
    {
        InnerMethodId = innerMethodId;
        CallerName = callerName;
        ParameterInstances = parameterInstances;
    }
}
