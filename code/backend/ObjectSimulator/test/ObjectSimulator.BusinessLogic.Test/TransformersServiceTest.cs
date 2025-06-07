using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.BusinessLogic.Test.TestData;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class TransformersServiceTest
{
    private readonly ITransformersService _transformerService = null!;
    private readonly Mock<ITransformersRepository> _transformerRepositoryMock = null!;

    public TransformersServiceTest()
    {
        _transformerRepositoryMock = new Mock<ITransformersRepository>(MockBehavior.Strict);
        _transformerService = new TransformersService(_transformerRepositoryMock.Object);
    }

    [TestMethod]
    public void TransformersService_GetAllTransformersNames_Ok()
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
