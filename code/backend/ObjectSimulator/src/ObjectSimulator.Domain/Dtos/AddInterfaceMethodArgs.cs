namespace ObjectSimulator.Domain.Dtos;

public record AddInterfaceMethodArgs(string MethodName, string ReturnTypeName, List<AddParameterArgs> Parameters)
{
    public string MethodName { get; set; } = MethodName;
    public string ReturnTypeName { get; set; } = ReturnTypeName;
    public List<AddParameterArgs> Parameters { get; set; } = Parameters;
}
