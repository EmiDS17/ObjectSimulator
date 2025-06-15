using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Test.TestData;

internal static class TransformerTestData
{
    internal static string GetTransformerNameTestData() => "String Transformer";

    internal static GetTransformersDto GetTransformerTestData()
        => new([
                new(GetTransformerNameTestData()),
                new("HTML Transformer")
            ]);
}
