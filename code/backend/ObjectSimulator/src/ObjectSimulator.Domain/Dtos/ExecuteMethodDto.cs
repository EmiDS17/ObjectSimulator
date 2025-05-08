namespace ObjectSimulator.Domain.Dtos;

public record ExecuteMethodDto()
{
    public int ObjectId { get; init; }
    public int MethodId { get; init; }

    public ExecuteMethodDto(int objectId, int methodId)
        : this()
    {
        ObjectId = objectId;
        MethodId = methodId;
    }
}
