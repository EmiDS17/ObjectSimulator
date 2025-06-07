namespace ObjectSimulator.Domain.Dtos;

public record ExecutedMethodResultDto()
{
    public string Result { get; init; } = null!;

    public ExecuteMethodResultTypeDto ResultType { get; init; }

    public ExecutedMethodResultDto(string result, ExecuteMethodResultTypeDto resultType = ExecuteMethodResultTypeDto.String)
        : this()
    {
        Result = result;
        ResultType = resultType;
    }
}
