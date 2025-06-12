using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.WebApi.Controllers;

namespace ObjectSimulator.WebApi.Test.Controllers;

[TestClass]
public class NamespacesControllerTest
{
    private Mock<INamespaceService> _serviceMock = null!;
    private NamespacesController _controller = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _serviceMock = new Mock<INamespaceService>(MockBehavior.Strict);
        _controller = new NamespacesController(_serviceMock.Object);
    }
    
    [TestMethod]
    public void CreateNamespace_ReturnsCreated()
    {
        // Arrange
        var expectedResult = 1;
        var args = new AddNamespaceArgs("TestNamespace");
        _serviceMock.Setup(x => x.CreateNamespace(args))
            .Returns(expectedResult).Verifiable();
        
        // Act
        var result = _controller.Create(args) as CreatedAtActionResult;
        
        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status201Created);
        result.Value.Should().Be(expectedResult);
        _serviceMock.Verify();
    }
}
