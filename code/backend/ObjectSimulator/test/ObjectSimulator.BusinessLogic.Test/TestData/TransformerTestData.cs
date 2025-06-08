using Moq;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Test.TestData;

internal static class TransformerTestData
{
    internal static string GetStringTransformerName() => "String Transformer";

    internal static AbstractTransformer GetStringTransformer()
    {
        var mock = new Mock<AbstractTransformer>();
        mock.Setup(x => x.GetName()).Returns("String Transformer");
        return mock.Object;
    }

    internal static AbstractTransformer GetHtmlTransformer()
    {
        var mock = new Mock<AbstractTransformer>();
        mock.Setup(x => x.GetName()).Returns("HTML Transformer");
        return mock.Object;
    }

    internal static List<Domain.Entities.AbstractTransformer> GetTransformers()
        => new([
                GetStringTransformer(),
                GetHtmlTransformer()
            ]);

    internal static GetTransformersDto GetAllTransformersNames()
        => new([.. GetTransformers().Select(t => new TransformerDto(t.GetName()))]);
}
