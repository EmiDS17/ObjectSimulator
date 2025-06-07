using System.Text;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Transformers.HtmlTransformers;

public class HtmlTransformer : AbstractTransformer
{
    public override ExecuteMethodResultTypeDto GetResultType() => ExecuteMethodResultTypeDto.Html;

    public override string GetName() => "HTML Transformer";

    public override ExecutedMethodResultDto Transform(string executeMethodResult)
    {
        var builder = new StringBuilder();

        foreach(var sentence in executeMethodResult.Split("\r\n"))
        {
            _ = sentence.Length > 0 ? builder.Append($"<p>{sentence.Trim()}</p>") : builder.Append("<br/>");
        }

        var html = $"<html><body><div>{builder.ToString()}</div></body></html>";

        return new ExecutedMethodResultDto(html);
    }
}
