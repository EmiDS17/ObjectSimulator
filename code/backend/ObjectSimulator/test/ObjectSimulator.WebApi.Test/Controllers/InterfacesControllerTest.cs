using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.WebApi.Controllers;

namespace ObjectSimulator.WebApi.Test.Controllers;

[TestClass]
public class InterfacesControllerTest
{
    private Mock<IInterfaceService> _serviceMock = null!;
    private InterfacesController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _serviceMock = new Mock<IInterfaceService>(MockBehavior.Strict);
        _controller = new InterfacesController(_serviceMock.Object);
    }

    [TestMethod]
    public void CreateInterface_ShouldReturnCreatedInterfaceId()
    {
        // Arrange
        var expectedResult = 1;
        var args = new AddInterfaceArgs(null, "TestInterface", "TestNamespace", []);

        _serviceMock.Setup(x => x.AddInterface(args))
            .Returns(expectedResult);

        // Act
        var result = _controller.Create(args) as CreatedAtActionResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status201Created);
        result.Value.Should().Be(expectedResult);
        _serviceMock.Verify(x => x.AddInterface(args), Times.Once);
    }

    [TestMethod]
    public void DeleteInterface_ShouldReturnNoContent()
    {
        // Arrange
        var interfaceId = 1;

        _serviceMock.Setup(x => x.RemoveInterface(interfaceId))
            .Verifiable();

        // Act
        var result = _controller.Delete(interfaceId) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.Verify(x => x.RemoveInterface(interfaceId), Times.Once);
    }

    [TestMethod]
    public void GetAllInterfaces_ShouldReturnInterfaceList()
    {
        // Arrange
        var interfaces = new InterfaceListDto([
            new AddInterfaceArgs(null, "TestInterface1", "TestNamespace1", []),
            new AddInterfaceArgs(null, "TestInterface2", "TestNamespace2", [])
        ]);

        _serviceMock.Setup(x => x.GetAllInterfaces())
            .Returns(interfaces);

        // Act
        var result = _controller.GetAll() as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        result.Value.Should().BeEquivalentTo(interfaces);
        _serviceMock.Verify(x => x.GetAllInterfaces(), Times.Once);
    }
}
