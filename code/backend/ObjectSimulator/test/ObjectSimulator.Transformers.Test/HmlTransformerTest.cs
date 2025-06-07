using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Transformers.HtmlTransformers;

namespace ObjectSimulator.Transformers.Test;

[TestClass]
public class HtmlTransformerTest
{
    [TestMethod]
    public void HtmlTransformer_GetResultType_Ok()
    {
        // Arrange
        var transformer = new HtmlTransformer();

        // Act
        var result = transformer.GetResultType();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(ExecuteMethodResultTypeDto.Html, result);
    }
}
