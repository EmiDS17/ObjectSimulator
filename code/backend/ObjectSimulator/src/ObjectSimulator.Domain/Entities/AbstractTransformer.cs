using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

public abstract class AbstractTransformer
{
    public virtual ExecuteMethodResultTypeDto GetResultType() => ExecuteMethodResultTypeDto.String;

    public abstract string GetName();

    public virtual ExecutedMethodResultDto Transform(string executeMethodResult) => new(executeMethodResult);
}
