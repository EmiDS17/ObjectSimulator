namespace ObjectSimulator.Domain.Dtos;

public record AddInterfaceArgs(int? Id, string Name, string NamespaceName, List<AddInterfaceMethodArgs> Methods)
{
    public int? Id { get; set; } = Id;
    public string Name { get; set; } = Name;
    public string NamespaceName { get; set; } = NamespaceName;
    public List<AddInterfaceMethodArgs> Methods { get; set; } = Methods;
}
