namespace ObjectSimulator.Domain.Dtos;

public record AddInterfaceArgs(string Name, string NamespaceName, List<AddInterfaceMethodArgs> Methods)
{
    public string Name { get; } = Name;
    public string NamespaceName { get; } = NamespaceName;
    public List<AddInterfaceMethodArgs> Methods { get; } = Methods;
}
