using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Transformers.StringTransformers;

namespace ObjectSimulator.Transformers.Test;

[TestClass]
public class StringTransformerTest
{
    [TestMethod]
    public void StringTransformer_GetResultType_Ok()
    {
        // Arrange
        var transformer = new StringTransformer();

        // Act
        var result = transformer.GetResultType();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(ExecuteMethodResultTypeDto.String, result);
    }

    [TestMethod]
    public void StringTransformer_GetName_Ok()
    {
        // Arrange
        var transformer = new StringTransformer();

        // Act
        var result = transformer.GetName();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("String Transformer", result);
    }
}
