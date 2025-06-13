using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.WebApi.Controllers;
using ObjectSimulator.WebApi.Test.TestData;

namespace ObjectSimulator.WebApi.Test.Controllers;

[TestClass]
public class TypesControllerTest
{
    private Mock<ISimulatedTypeService> _simulatedTypeServiceMock = null!;
    private TypesController _controller = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeServiceMock  = new Mock<ISimulatedTypeService>(MockBehavior.Strict);
        _controller = new TypesController(_simulatedTypeServiceMock.Object);
    }
    
    [TestMethod]
    public void ExecuteMethodTest_Ok_Returns_String_OkObjectResult()
    {
        // Arrange
        var classId = 1;
        var inputArgs = ClassTestData.GetExecuteMethodDto();
        _simulatedTypeServiceMock.Setup(x => x.ExecuteMethod(classId, inputArgs))
            .Returns(ClassTestData.GetExecutedMethodResultDto());

        // Act
        var result = _controller.ExecuteMethod(classId, inputArgs) as OkObjectResult;

        // Assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        var dyna = (result.Value as dynamic) as ExecutedMethodResultDto;
        Assert.IsNotNull(dyna);
        dyna.Result.Should().Be(ClassTestData.GetExecutedMethodResultDto().Result);
        _simulatedTypeServiceMock.Verify(x => x.ExecuteMethod(classId, inputArgs), Times.Once);
    }
}
