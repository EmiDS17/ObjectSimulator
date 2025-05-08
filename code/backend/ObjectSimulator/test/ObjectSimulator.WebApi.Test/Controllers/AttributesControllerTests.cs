using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;
using ObjectSimulator.WebApi.Controllers;
using ObjectSimulator.WebApi.Test.TestData;

namespace ObjectSimulator.WebApi.Test.Controllers;

[TestClass()]
public class AttributesControllerTests
{
    private readonly Mock<IAttributeService> _serviceMock = new Mock<IAttributeService>(MockBehavior.Strict);
    private readonly AttributesController _controller = null;

    public AttributesControllerTests()
    {
        _controller = new AttributesController(_serviceMock.Object);
    }

    [TestMethod()]
    public void CreateAttributeTest_Ok_Returns_Created()
    {
        // Arrange
        var expectedResult = AttributeTestData.GetClassAttributeDto();
        var classId = 1;
        _serviceMock.Setup(x => x.CreateAttribute(classId, It.IsAny<ClassAttributeDto>()));

        // Act
        var result = _controller.CreateAttribute(classId, expectedResult) as CreatedResult;

        // Assert
        result.Should().NotBeNull();
        _serviceMock.Verify(x => x.CreateAttribute(classId, It.IsAny<ClassAttributeDto>()), Times.Once);
    }

    [TestMethod()]
    public void DeleteAttributeTest_Ok_Returns_NoContent()
    {
        // Arrange
        var attributeId = 1;
        _serviceMock.Setup(x => x.DeleteAttribute(attributeId));

        // Act
        var result = _controller.DeleteAttribute(attributeId) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.Verify(x => x.DeleteAttribute(attributeId), Times.Once);
    }

    [TestMethod()]
    public void ModifyAttributeTest_Ok_Returns_NoContent()
    {
        // Arrange
        var expectedResult = AttributeTestData.GetClassAttributeDto();
        _serviceMock.Setup(x => x.ModifyAttribute(It.IsAny<ClassAttributeDto>()));

        // Act
        var result = _controller.ModifyAttribute(expectedResult) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.Verify(x => x.ModifyAttribute(It.IsAny<ClassAttributeDto>()), Times.Once);
    }
}
