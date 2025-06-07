using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.WebApi.Controllers;
using ObjectSimulator.WebApi.Test.TestData;

namespace ObjectSimulator.WebApi.Test.Controllers;

[TestClass()]
public class TransformerControllerTests
{
    private readonly Mock<ITransformersService> _serviceMock = new Mock<ITransformersService>(MockBehavior.Strict);
    private readonly TransformersController _controller = null;

    public TransformerControllerTests()
    {
        _controller = new TransformersController(_serviceMock.Object);
    }

    [TestMethod()]
    public void GetTransformers_Returns_Ok()
    {
        // Arrange
        var expectedResult = TransformerTestData.GetTransformerTestData();
        _serviceMock.Setup(x => x.GetAllTransformersNames()).Returns(expectedResult);

        // Act
        var result = _controller.GetAll() as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        var classDto = result.Value as GetTransformersDto;
        classDto.Should().BeEquivalentTo(expectedResult);
        _serviceMock.Verify(x => x.GetAllTransformersNames(), Times.Once);
    }

    [TestMethod()]
    public void GetTransformers_Returns_Empty()
    {
        // Arrange
        var expectedResult = new GetTransformersDto([]);
        _serviceMock.Setup(x => x.GetAllTransformersNames()).Returns(expectedResult);

        // Act
        var result = _controller.GetAll() as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        var classDto = result.Value as GetTransformersDto;
        classDto.Should().BeEquivalentTo(expectedResult);
        _serviceMock.Verify(x => x.GetAllTransformersNames(), Times.Once);
    }
}
