using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class MethodServiceTest
{
    private IMethodService _methodService = null!;
    private Mock<IMethodRepository> _methodRepositoryMock = null!;
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepositoryMock = null!;

    private Method _testMethod = null!;

    [TestInitialize]
    public void Setup()
    {
        _methodRepositoryMock = new Mock<IMethodRepository>(MockBehavior.Strict);
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _methodService = new MethodService(_methodRepositoryMock.Object, _simulatedTypeRepositoryMock.Object);

        _testMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );
    }

    [TestMethod]
    public void AddParameter_ValidInput_AddsParameter()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var simulatedType = new SimulatedType { Name = simulatedTypeName };
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(simulatedType);

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddParameter(methodId, addParameterArgs);

        // Assert
        act.Should().NotThrow();
        _testMethod.Parameters.Should().HaveCount(1);
        var addedParameter = _testMethod.Parameters[0];
        addedParameter.Name.Should().Be(parameterName);
        addedParameter.SimulatedType.Should().Be(simulatedType);
        _methodRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddLocalVariable_ValidInput_AddsLocalVariable()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var simulatedType = new SimulatedType { Name = simulatedTypeName };
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(simulatedType);

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddLocalVariable(methodId, addLocalVariableArgs);

        // Assert
        act.Should().NotThrow();
        _testMethod.LocalVariables.Should().HaveCount(1);
        var addedLocalVariable = _testMethod.LocalVariables[0];
        addedLocalVariable.Name.Should().Be(localVariableName);
        addedLocalVariable.SimulatedType.Should().Be(simulatedType);
        _methodRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddParameter_WhenMethodNotFound_ThrowsException()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _methodService.AddParameter(methodId, addParameterArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Method not found.");
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddParameter_WhenSimulatedTypeNotFound_ThrowsException()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _methodService.AddParameter(methodId, addParameterArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage($"Type '{simulatedTypeName}' not found.");
        _methodRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddLocalVariable_WhenMethodNotFound_ThrowsException()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _methodService.AddLocalVariable(methodId, addLocalVariableArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Method not found.");
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddLocalVariable_WhenSimulatedTypeNotFound_ThrowsException()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _methodService.AddLocalVariable(methodId, addLocalVariableArgs);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage($"Type '{simulatedTypeName}' not found.");
        _methodRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }
}
