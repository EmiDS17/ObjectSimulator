namespace ObjectSimulator.Domain.Dtos;

public record ImplementInterfaceArgs
{
    public string InterfaceName { get; init; }
    public List<AddMethodArgs> Methods { get; init; } = [];

    public ImplementInterfaceArgs(string interfaceName, List<AddMethodArgs> methods)
    {
        InterfaceName = interfaceName;
        Methods = methods;
    }
}
