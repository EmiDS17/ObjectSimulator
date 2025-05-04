namespace ObjectSimulator.Domain.ViewModels;

public record AddInnerMethodCallArgs()
{
    public int InnerMethodId { get; init; }
    public string CallerName { get; init; } = null!;

    public AddInnerMethodCallArgs(int innerMethodId, string callerName)
        : this()
    {
        InnerMethodId = innerMethodId;
        CallerName = callerName;
    }
}
