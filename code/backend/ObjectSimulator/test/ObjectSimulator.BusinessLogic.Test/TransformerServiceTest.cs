using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.BusinessLogic.Test.TestData;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class TransformerServiceTest
{
    private readonly ITransformerService _transformerService = null!;
    private readonly Mock<ITransformerRepository> _transformerRepositoryMock = null!;

    public TransformerServiceTest()
    {
        _transformerRepositoryMock = new Mock<ITransformerRepository>(MockBehavior.Strict);
        _transformerService = new TransformerService(_transformerRepositoryMock.Object);
    }

    [TestMethod]
    public void GetAllTransformersNames_Ok()
    {
        // Arrange
        var expectedTransformers = TransformerTestData.GetAllTransformersNames();
        _transformerRepositoryMock.Setup(x => x.GetAvailableTransformers())
            .Returns(TransformerTestData.GetTransformers());

        // Act
        var result = _transformerService.GetAllTransformersNames();

        // Assert
        result.Should().NotBeNull();
        result.Transformers.Should().HaveCount(expectedTransformers.Transformers.Count);
        _transformerRepositoryMock.Verify(x => x.GetAvailableTransformers(), Times.Once);
        for(var i = 0; i < expectedTransformers.Transformers.Count; i++)
        {
            result.Transformers[i].Name.Should().Be(expectedTransformers.Transformers[i].Name);
        }
    }
}
