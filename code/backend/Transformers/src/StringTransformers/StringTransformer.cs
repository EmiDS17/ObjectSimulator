using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Transformers.StringTransformers;

public class StringTransformer : AbstractTransformer
{
    public override ExecuteMethodResultTypeDto GetResultType() => ExecuteMethodResultTypeDto.String;

    public override string GetName() => "String Transformer";
}
