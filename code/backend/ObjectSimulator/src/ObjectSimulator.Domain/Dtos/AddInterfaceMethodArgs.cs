namespace ObjectSimulator.Domain.Dtos;

public record AddInterfaceMethodArgs(string MethodName, string ReturnTypeName, List<AddParameterArgs> Parameters)
{
    public string MethodName { get; } = MethodName;
    public string ReturnTypeName { get; } = ReturnTypeName;
    public List<AddParameterArgs> Parameters { get; } = Parameters;
}
