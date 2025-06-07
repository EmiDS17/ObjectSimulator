using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Transformers.HtmlTransformers;

public class HtmlTransformer : AbstractTransformer
{
    public override ExecuteMethodResultTypeDto GetResultType() => ExecuteMethodResultTypeDto.Html;

    public override string GetName() => "HTML Transformer";

    public override ExecutedMethodResultDto Transform(string executeMethodResult)
    {
        return new ExecutedMethodResultDto("<html><body><div><p>Hello</p><p>World!</p></div></body></html>");
    }
}
