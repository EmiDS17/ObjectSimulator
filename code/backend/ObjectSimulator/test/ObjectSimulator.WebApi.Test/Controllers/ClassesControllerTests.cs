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
public class ClassesControllerTests
{
    private readonly Mock<IClassService> _serviceMock = new Mock<IClassService>(MockBehavior.Strict);
    private readonly Mock<IMethodService> _methodServiceMock = new Mock<IMethodService>(MockBehavior.Strict);
    private readonly ClassesController _controller;

    public ClassesControllerTests()
    {
        _controller = new ClassesController(_serviceMock.Object, _methodServiceMock.Object);
    }

    [TestMethod()]
    public void CreateTest_Ok_ReturnsData_CreatedAtActionResult()
    {
        // Arrange
        var expectedResult = ClassTestData.GetClassDto();
        _serviceMock.Setup(x => x.CreateClass(It.IsAny<ClassDto>()))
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
    public void GetAllTest_Ok_ReturnsData_OkObjectResult()
    {
        // Arrange
        var expectedResult = ClassTestData.GetClassListDto();
        _serviceMock.Setup(x => x.GetAllClasses())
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
    public void GetByIdTest_Ok_ReturnsData_OkObjectResult()
    {
        // Arrange
        var classId = 1;
        var expectedResult = ClassTestData.GetClassDto();
        _serviceMock.Setup(x => x.GetClass(classId))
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
    public void PutByIdTest_Ok_Returns_NoContentResult()
    {
        // Arrange
        var classId = 1;
        var expectedResult = ClassTestData.GetClassDataDto();
        _serviceMock.Setup(x => x.ModifyClass(classId, expectedResult));

        // Act
        var result = _controller.Update(classId, expectedResult) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.Verify(x => x.ModifyClass(classId, expectedResult), Times.Once);
    }

    [TestMethod()]
    public void DeleteByIdTest_Ok_Returns_NoContentResult()
    {
        // Arrange
        var classId = 1;
        _serviceMock.Setup(x => x.DeleteClass(classId));

        // Act
        var result = _controller.Delete(classId) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.Verify(x => x.DeleteClass(classId), Times.Once);
    }

    [TestMethod()]
    public void AddMethodTest_Ok_ReturnsData_CreatedAtActionResult()
    {
        // Arrange
        var classId = 1;
        var inputArgs = ClassTestData.GetAddMethodArgs();
        _methodServiceMock.Setup(x => x.AddMethod(classId, inputArgs))
            .Returns(2);

        // Act
        var result = _controller.CreateMethod(classId, inputArgs) as CreatedAtActionResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status201Created);
        var methodId = result.Value as dynamic;
        Assert.IsNotNull(methodId);
        _methodServiceMock.Verify(x => x.AddMethod(classId, inputArgs), Times.Once);
    }

    [TestMethod()]
    public void DeleteMethodTest_Ok_Returns_NoContentResult()
    {
        // Arrange
        var classId = 1;
        var methodId = 2;
        _methodServiceMock.Setup(x => x.RemoveMethod(classId, methodId));

        // Act
        var result = _controller.Delete(classId, methodId) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _methodServiceMock.Verify(x => x.RemoveMethod(classId, methodId), Times.Once);
    }

    [TestMethod()]
    public void CreateParameterTest_Ok_Returns_OkCreated()
    {
        // Arrange
        var classId = 1;
        var methodId = 2;
        var inputArgs = ClassTestData.GetAddParameterArgs();
        _methodServiceMock.Setup(x => x.AddParameter(methodId, inputArgs));

        // Act
        var result = _controller.AddParameter(classId, methodId, inputArgs) as CreatedResult;

        // Assert
        result.Should().NotBeNull();
        _methodServiceMock.Verify(x => x.AddParameter(methodId, inputArgs), Times.Once);
    }

    [TestMethod()]
    public void AddLocalVariableTest_Ok_Returns_OkCreated()
    {
        // Arrange
        var classId = 1;
        var methodId = 2;
        var inputArgs = ClassTestData.GetAddLocalVariableArgs();
        _methodServiceMock.Setup(x => x.AddLocalVariable(methodId, inputArgs));

        // Act
        var result = _controller.AddLocalVariable(classId, methodId, inputArgs) as CreatedResult;

        // Assert
        result.Should().NotBeNull();
        _methodServiceMock.Verify(x => x.AddLocalVariable(methodId, inputArgs), Times.Once);
    }

    [TestMethod()]
    public void AddInnerMethodCallTest_Ok_Returns_OkCreated()
    {
        // Arrange
        var classId = 1;
        var methodId = 2;
        var inputArgs = ClassTestData.GetAddInnerMethodCallArgs();
        _methodServiceMock.Setup(x => x.AddInnerMethodCall(classId, methodId, inputArgs));

        // Act
        var result = _controller.AddInnerMethodCall(classId, methodId, inputArgs) as CreatedResult;

        // Assert
        result.Should().NotBeNull();
        _methodServiceMock.Verify(x => x.AddInnerMethodCall(classId, methodId, inputArgs), Times.Once);
    }

    [TestMethod()]
    public void ExecuteMethodTest_Ok_Returns_String_OkObjectResult()
    {
        // Arrange
        var classId = 1;
        var inputArgs = ClassTestData.GetExecuteMethodDto();
        _serviceMock.Setup(x => x.ExecuteMethod(classId, inputArgs))
            .Returns(ClassTestData.GetExecutedMethodResultDto());

        // Act
        var result = _controller.ExecuteMethod(classId, inputArgs) as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        var dyna = (result.Value as dynamic) as ExecutedMethodResultDto;
        Assert.IsNotNull(dyna);
        dyna.Result.Should().Be(ClassTestData.GetExecutedMethodResultDto().Result);
        _serviceMock.Verify(x => x.ExecuteMethod(classId, inputArgs), Times.Once);
    }

    [TestMethod]
    public void ImplementInterface_ShouldReturn200Ok_WhenSuccessful()
    {
        // Arrange
        var classId = 1;
        var args = new ImplementInterfaceArgs("IExampleInterface", []);
        _serviceMock.Setup(x => x.ImplementInterface(classId, args));

        // Act
        var result = _controller.ImplementInterface(classId, args) as OkResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        _serviceMock.Verify(x => x.ImplementInterface(classId, args), Times.Once);
    }

    [TestMethod]
    public void RemoveInterface_ShouldReturn204NoContent_WhenSuccessful()
    {
        // Arrange
        var classId = 1;
        var interfaceId = 2;
        _serviceMock.Setup(x => x.RemoveInterfaceImplementation(classId, interfaceId))
            .Verifiable();

        // Act
        var result = _controller.RemoveInterfaceImplementation(classId, interfaceId) as NoContentResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status204NoContent);
        _serviceMock.VerifyAll();
    }
}
