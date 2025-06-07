using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class MethodConstructionHelperTest
{
    private IMethodConstructionHelper _methodConstructionHelper = null!;
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepositoryMock = null!;
    private Method _testMethod = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>();
        _methodConstructionHelper = new MethodConstructionHelper(_simulatedTypeRepositoryMock.Object);
        
        _testMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        ) { Id = 1 };
    }
    
    [TestMethod]
    public void AddParameter_WhenSimulatedTypeNotFound_ThrowsException()
    {
        // Arrange
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);
        
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _methodConstructionHelper.AddParametersToMethod(_testMethod, [addParameterArgs]);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{simulatedTypeName}' not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }
    
    [TestMethod]
    public void AddParameter_ValidInput_AddsParameterToMethod()
    {
        // Arrange
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);
        
        var simulatedType = new SimulatedType(simulatedTypeName);
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(simulatedType);

        // Act
        _methodConstructionHelper.AddParametersToMethod(_testMethod, [addParameterArgs]);

        // Assert
        _testMethod.Parameters.Should().HaveCount(1);
        _testMethod.Parameters[0].Name.Should().Be(parameterName);
        _testMethod.Parameters[0].SimulatedType.Should().Be(simulatedType);
        _simulatedTypeRepositoryMock.VerifyAll();
    }
}
