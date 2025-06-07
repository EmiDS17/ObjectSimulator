using Moq;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Transformers.Test;

[TestClass]
public class HtmlTransformerTest
{
    [TestMethod]
    public void HtmlTransformer_GetResultType_Ok()
    {
        // Arrange
        var transformer = new Mock<AbstractTransformer>().Object;

        // Act
        var result = transformer.GetResultType();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(ExecuteMethodResultTypeDto.String, result);
    }
}
