namespace ObjectSimulator.Domain.Dtos;

public record AddInterfaceArgs(string Name, List<AddInterfaceMethodArgs> Methods)
{
    public string Name { get; set; } = Name;
    public List<AddInterfaceMethodArgs> Methods { get; set; } = Methods;
}
