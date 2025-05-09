namespace ObjectSimulator.Domain.Dtos;

public record ExecutedMethodResultDto()
{
    public string Result { get; init; } = null!;

    public ExecutedMethodResultDto(string result)
        : this()
    {
        Result = result;
    }
}
