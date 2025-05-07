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
public class ClassControllerTests
{
    private readonly Mock<IClassService> _serviceMock = new Mock<IClassService>(MockBehavior.Strict);
    private readonly ClassController _controller = null;

    public ClassControllerTests()
    {
        _controller = new ClassController(_serviceMock.Object);
    }

    [TestMethod()]
    public void CreateTest_Ok_ReturnsCreatedClass()
    {
        // Arrange
        var expectedResult = ClassTestData.GetClassDto();
        _serviceMock!.Setup(x => x.CreateClass(It.IsAny<ClassDto>()))
            .Returns(expectedResult);

        // Act
        var result = _controller.Create(expectedResult) as CreatedAtActionResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status201Created);
        var classDto = result.Value as ClassDto;
        classDto.Should().BeEquivalentTo<ClassDto>(expectedResult);
        _serviceMock.Verify(x => x.CreateClass(It.IsAny<ClassDto>()), Times.Once);
    }

    [TestMethod()]
    public void GetAllTest_Ok_ReturnsData()
    {
        // Arrange
        var expectedResult = ClassTestData.GetClassListDto();
        _serviceMock!.Setup(x => x.GetAllClasses())
            .Returns(expectedResult);

        // Act
        var result = _controller.GetAll() as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        var classDto = result.Value as ClassListDto;
        classDto.Should().BeEquivalentTo<ClassListDto>(expectedResult);
        _serviceMock.Verify(x => x.GetAllClasses(), Times.Once);
    }

    [TestMethod()]
    public void GetByIdTest_Ok_ReturnsData()
    {
        // Arrange
        var classId = 1;
        var expectedResult = ClassTestData.GetClassDto();
        _serviceMock!.Setup(x => x.GetClass(classId))
            .Returns(expectedResult);

        // Act
        var result = _controller.Get(classId) as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        var classDto = result.Value as ClassDto;
        classDto.Should().BeEquivalentTo<ClassDto>(expectedResult);
        _serviceMock.Verify(x => x.GetClass(classId), Times.Once);
    }

    [TestMethod()]
    public void PutByIdTest_Ok_ReturnsData()
    {
        // Arrange
        var classId = 1;
        var expectedResult = ClassTestData.GetClassDataDto();
        _serviceMock!.Setup(x => x.ModifyClass(classId, expectedResult));

        // Act
        var result = _controller.Update(classId, expectedResult) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.Verify(x => x.ModifyClass(classId, expectedResult), Times.Once);
    }

    [TestMethod()]
    public void DeleteByIdTest_Ok_ReturnsData()
    {
        // Arrange
        var classId = 1;
        _serviceMock!.Setup(x => x.DeleteClass(classId));

        // Act
        var result = _controller.Delete(classId) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.Verify(x => x.DeleteClass(classId), Times.Once);
    }
}
