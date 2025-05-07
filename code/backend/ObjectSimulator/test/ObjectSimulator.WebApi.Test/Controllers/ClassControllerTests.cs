using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.WebApi.Controllers;
using ObjectSimulator.WebApi.Test.TestData;

namespace ObjectSimulator.WebApi.Test.Controllers;

[TestClass()]
public class ClassControllerTests
{
    private Mock<IClassService>? _serviceMock;
    private ClassController? _controller;

    [TestInitialize]
    public void SetUp()
    {
        _serviceMock = new Mock<IClassService>(MockBehavior.Strict);
        _controller = new ClassController(_serviceMock.Object);
    }

    [TestMethod()]
    public void CreateTest_Ok_ReturnsCreatedClass()
    {
        // Arrange
        Class classInstance = ClassTestData.GetClass();
        ClassDto expectedClassDto = ClassTestData.GetClassDto();
        _serviceMock!.Setup(x => x.CreateClass(It.IsAny<ClassDto>()))
            .Returns(expectedClassDto);

        // Act
        var result = _controller!.Create(expectedClassDto) as CreatedAtActionResult;

        // Assert
        var classDto = result.Value as ClassDto;
        classDto.Should().BeEquivalentTo<ClassDto>(expectedClassDto!);
        _serviceMock.Verify(x => x.CreateClass(It.IsAny<ClassDto>()), Times.Once);
    }

    [TestMethod()]
    public void GetAllTest_Ok_ReturnsData()
    {
        // Arrange
        _serviceMock!.Setup(x => x.GetAllClasses())
            .Returns(ClassTestData.GetClassListDto());

        // Act
        var result = _controller!.GetAll() as OkObjectResult;

        // Assert
        var classDto = result.Value as ClassListDto;
        classDto.Should().BeEquivalentTo<ClassListDto>(ClassTestData.GetClassListDto());
        _serviceMock.Verify(x => x.GetAllClasses(), Times.Once);
    }

    [TestMethod()]
    public void GetByIdTest_Ok_ReturnsData()
    {
        // Arrange
        var classId = 1;
        ClassDto expectedClassDto = ClassTestData.GetClassDto();
        _serviceMock!.Setup(x => x.GetClass(classId))
            .Returns(expectedClassDto);

        // Act
        var result = _controller!.Get(classId) as OkObjectResult;

        // Assert
        var classDto = result.Value as ClassDto;
        classDto.Should().BeEquivalentTo<ClassDto>(expectedClassDto!);
        _serviceMock.Verify(x => x.GetClass(classId), Times.Once);
    }
}
