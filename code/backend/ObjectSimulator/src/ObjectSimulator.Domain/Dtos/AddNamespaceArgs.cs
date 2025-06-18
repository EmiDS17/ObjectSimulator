namespace ObjectSimulator.Domain.Dtos;

public record AddNamespaceArgs()
{
    public string NamespaceName { get; init; } = null!;
    public string? ParentNamespaceName { get; init; }

    public AddNamespaceArgs(string namespaceName, string? parentNamespaceName = null)
        : this()
    {
        NamespaceName = namespaceName;
        ParentNamespaceName = parentNamespaceName;
    }
}
