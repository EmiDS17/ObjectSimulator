namespace ObjectSimulator.Domain.Dtos;

public record ExecuteMethodDto()
{
    public int ObjectId { get; init; }
    public int MethodId { get; init; }
    public List<AddParameterInstanceArgs> ParameterInstances { get; init; } = null!;
    public string? TransformerName { get; init; }

    public ExecuteMethodDto(int objectId, int methodId, List<AddParameterInstanceArgs> parameterInstances,
        string? transformerName = null)
        : this()
    {
        ObjectId = objectId;
        MethodId = methodId;
        ParameterInstances = parameterInstances;
        TransformerName = transformerName;
    }
}
