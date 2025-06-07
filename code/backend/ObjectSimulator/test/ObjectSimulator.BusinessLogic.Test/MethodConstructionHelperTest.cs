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
    private Mock<IMethodReachabilityValidator> _methodReachabilityValidator = null!;
    private Mock<IMethodRepository> _methodRepository = null!;
    private Method _testMethod = null!;

    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>();
        _methodRepository = new Mock<IMethodRepository>();
        _methodReachabilityValidator = new Mock<IMethodReachabilityValidator>();
        _methodConstructionHelper = new MethodConstructionHelper(
            _simulatedTypeRepositoryMock.Object,
            _methodRepository.Object,
            _methodReachabilityValidator.Object
        );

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
    public void AddParameters_WhenSimulatedTypeNotFound_ThrowsException()
    {
        // Arrange
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _methodConstructionHelper.AddParameters(_testMethod, [addParameterArgs]);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{simulatedTypeName}' not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddParameters_ValidInput_AddsParameterToMethod()
    {
        // Arrange
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);

        var simulatedType = new SimulatedType(simulatedTypeName);
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(simulatedType);

        // Act
        _methodConstructionHelper.AddParameters(_testMethod, [addParameterArgs]);

        // Assert
        _testMethod.Parameters.Should().HaveCount(1);
        _testMethod.Parameters[0].Name.Should().Be(parameterName);
        _testMethod.Parameters[0].SimulatedType.Should().Be(simulatedType);
        _simulatedTypeRepositoryMock.VerifyAll();
    }


    [TestMethod]
    public void AddLocalVariables_WhenSimulatedTypeNotFound_ThrowsException()
    {
        // Arrange
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, simulatedTypeName);

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _methodConstructionHelper.AddLocalVariables(_testMethod, [addLocalVariableArgs]);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{simulatedTypeName}' not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddLocalVariables_WhenInstanceTypeNotFound_ThrowsException()
    {
        // Arrange
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var instanceTypeName = "InstanceType";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, instanceTypeName);

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(new SimulatedType(simulatedTypeName)).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(instanceTypeName))
            .Returns((SimulatedType?)null).Verifiable();

        // Act
        var act = () => _methodConstructionHelper.AddLocalVariables(_testMethod, [addLocalVariableArgs]);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{instanceTypeName}' not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }
    
    [TestMethod]
    public void AddLocalVariables_ValidInput_AddsLocalVariableToMethod()
    {
        // Arrange
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var instanceTypeName = "InstanceType1";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, instanceTypeName);

        var simulatedType = new SimulatedType(simulatedTypeName);
        var instanceType = new SimulatedType(instanceTypeName);
        
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(simulatedType);
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(instanceTypeName))
            .Returns(instanceType);

        // Act
        _methodConstructionHelper.AddLocalVariables(_testMethod, [addLocalVariableArgs]);

        // Assert
        _testMethod.LocalVariables.Should().HaveCount(1);
        _testMethod.LocalVariables[0].Name.Should().Be(localVariableName);
        _testMethod.LocalVariables[0].ReferenceType.Should().Be(simulatedType);
        _testMethod.LocalVariables[0].InstanceType.Should().Be(instanceType);
        _simulatedTypeRepositoryMock.VerifyAll();
    }
}
