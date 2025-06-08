using FluentAssertions;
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
        var expectedResult = new ExecutedMethodResultDto("<html><body><div><p>Hello</p><p>World!</p></div></body></html>");

        // Act
        var result = transformer.Transform("Hello \r\nWorld!");

        // Assert
        result.Should().BeEquivalentTo(expectedResult);
    }
}
