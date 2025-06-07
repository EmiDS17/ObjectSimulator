namespace ObjectSimulator.Domain.Dtos;

public record ExecuteMethodDto()
{
    public int ObjectId { get; init; }
    public int MethodId { get; init; }
    public string? TransformerName { get; init; }

    public ExecuteMethodDto(int objectId, int methodId, string? transformerName = null)
        : this()
    {
        ObjectId = objectId;
        MethodId = methodId;
        TransformerName = transformerName;
    }
}
