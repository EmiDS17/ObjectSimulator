using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Transformers.HtmlTransformers;
using ObjectSimulator.Transformers.StringTransformers;

namespace ObjectSimulator.DataAccess.Test.TestData;
internal static class TransformerRepositoryTestData
{
    internal static List<AbstractTransformer> GetTransformers()
    =>
    [
        new StringTransformer(),
        new HtmlTransformer()
    ];
}
