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

    [TestMethod]
    public void HtmlTransformer_GetName_Ok()
    {
        // Arrange
        var transformer = new HtmlTransformer();

        // Act
        var result = transformer.GetName();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("HTML Transformer", result);
    }

    [TestMethod]
    public void HtmlTransformer_Transform_Ok()
    {
        // Arrange
        var transformer = new HtmlTransformer();

        var input = new ExecutedMethodResultDto("Hello,\r\nWorld!");

        // Act
        var result = transformer.Transform(input.Result);

        // Assert
        Assert.AreEqual(input, result);
    }
}
