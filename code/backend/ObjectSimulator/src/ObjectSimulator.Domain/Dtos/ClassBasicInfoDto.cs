namespace ObjectSimulator.Domain.Dtos;

public record ClassBasicInfoDto()
{
    public int ClassId { get; init; }
    public string ClassName { get; init; } = null!;

    public ClassBasicInfoDto(int classId, string className)
        : this()
    {
        ClassId = classId;
        ClassName = className;
    }
}
