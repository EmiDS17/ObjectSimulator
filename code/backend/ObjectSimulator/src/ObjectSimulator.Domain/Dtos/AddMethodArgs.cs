namespace ObjectSimulator.Domain.Dtos;

public record AddMethodArgs
{
    public string MethodName { get; init; }
    public bool IsAbstract { get; init; }
    public bool IsSealed { get; init; }
    public bool IsStatic { get; init; }
    public bool IsVirtual { get; init; }
    public bool IsOverride { get; init; }
    public string ReturnTypeName { get; init; }
    public string AccessTypeName { get; init; }
    public List<AddParameterArgs> Parameters { get; init; }
    public List<AddLocalVariableArgs> LocalVariables { get; init; }
    public List<AddInnerMethodCallArgs> InnerMethodCalls { get; init; }

    public AddMethodArgs(string methodName, bool isAbstract, bool isSealed, bool isStatic, bool isVirtual,
        bool isOverride, string returnTypeName,
        string accessTypeName,
        List<AddParameterArgs>? parameters = null, List<AddLocalVariableArgs>? localVariables = null,
        List<AddInnerMethodCallArgs>? innerMethodCalls = null)
    {
        MethodName = methodName;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        IsStatic = isStatic;
        IsVirtual = isVirtual;
        IsOverride = isOverride;
        ReturnTypeName = returnTypeName;
        AccessTypeName = accessTypeName;
        Parameters = parameters ?? [];
        LocalVariables = localVariables ?? [];
        InnerMethodCalls = innerMethodCalls ?? [];
    }
}
