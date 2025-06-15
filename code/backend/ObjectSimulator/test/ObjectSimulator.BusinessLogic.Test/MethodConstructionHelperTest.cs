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
    private Mock<IMethodReachabilityValidator> _methodReachabilityValidatorMock = null!;
    private Mock<IParameterInstanceValidator> _parameterInstanceValidatorMock = null!;
    private Mock<IMethodRepository> _methodRepository = null!;
    private Class _testClass = null!;
    private Method _testMethod = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _methodRepository = new Mock<IMethodRepository>(MockBehavior.Strict);
        _methodReachabilityValidatorMock = new Mock<IMethodReachabilityValidator>(MockBehavior.Strict);
        _parameterInstanceValidatorMock = new Mock<IParameterInstanceValidator>(MockBehavior.Strict);
        _methodConstructionHelper = new MethodConstructionHelper(
            _simulatedTypeRepositoryMock.Object,
            _methodRepository.Object,
            _methodReachabilityValidatorMock.Object,
            _parameterInstanceValidatorMock.Object
        );

        _testNamespace = new Namespace("TestNamespace");

        var objectClass = new Class("Object", false, false, null, _testNamespace);

        _testClass = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass,
            @namespace: _testNamespace
        );

        _testMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        )
        { Id = 1 };

        _testClass.Methods.Add(_testMethod);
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

        var simulatedType = new SimulatedType(simulatedTypeName, _testNamespace);
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(simulatedType);

        // Act
        _methodConstructionHelper.AddParameters(_testMethod, [addParameterArgs]);

        // Assert
        _testMethod.Parameters.Should().HaveCount(1);
        _testMethod.Parameters[0].Name.Should().Be(parameterName);
        _testMethod.Parameters[0].ReferenceType.Should().Be(simulatedType);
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
            .Returns(new SimulatedType(simulatedTypeName, _testNamespace)).Verifiable();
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
        var instanceTypeName = "SimulatedType1";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, instanceTypeName);

        var simulatedType = new SimulatedType(simulatedTypeName, _testNamespace);
        var instanceType = new SimulatedType(instanceTypeName, _testNamespace);

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(simulatedType);
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(instanceTypeName))
            .Returns(instanceType);

        // Act
        _methodConstructionHelper.AddLocalVariables(_testMethod, [addLocalVariableArgs]);

        // Assert
        _testMethod.LocalVariables.Should().HaveCount(1);
        _testMethod.LocalVariables[0].Name.Should().Be(localVariableName);
        _testMethod.LocalVariables[0].ReferenceType.Name.Should().Be(simulatedType.Name);
        _testMethod.LocalVariables[0].InstanceType.Name.Should().Be(instanceType.Name);
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsNotReachable_ThrowsException()
    {
        // Arrange
        var innerMethodId = 9999;
        var callerName = "base";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName, parameterInstances: []);

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("private"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        )
        { Id = innerMethodId };

        _testClass.BaseClass!.AddMethod(innerMethod);

        _methodRepository.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, innerMethod))
            .Returns(false).Verifiable();

        // Act
        var act = () => _methodConstructionHelper.AddInnerMethodCalls(_testClass, _testMethod, [args]);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("This method call is not reachable from the current method.");
        _methodReachabilityValidatorMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsReachable_AddsInnerMethodCall()
    {
        // Arrange
        var innerMethodId = _testMethod.Id;
        var callerName = "this";
        var parameter = new Parameter("param1", new SimulatedType("int", _testNamespace));
        _testMethod.AddParameter(parameter);

        var parameterInstanceArgs = new AddParameterInstanceArgs(parameter.Name, parameter.ReferenceType.Name);
        var parameterInstance = new ParameterInstance(
            parameterName: parameterInstanceArgs.ParameterName,
            instanceType: parameter.ReferenceType
        );

        var parameterInstances = new List<ParameterInstance> { parameterInstance };


        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName, parameterInstances: [parameterInstanceArgs]);

        _methodRepository.Setup(m => m.GetById(innerMethodId))
            .Returns(_testMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv =>
                mv.IsReachable(_testClass, _testMethod, _testMethod))
            .Returns(true).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(parameterInstanceArgs.InstanceTypeName))
            .Returns(parameter.ReferenceType).Verifiable();

        _parameterInstanceValidatorMock.Setup(p =>
            p.Validate(_testMethod.Parameters, It.Is<List<ParameterInstance>>(l =>
                l.Count == 1 &&
                l[0].ParameterName == parameterInstance.ParameterName &&
                l[0].InstanceType == parameterInstance.InstanceType
            ))).Verifiable();

        // Act
        var act = () => _methodConstructionHelper.AddInnerMethodCalls(_testClass, _testMethod, [args]);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(_testMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _methodReachabilityValidatorMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _parameterInstanceValidatorMock.VerifyAll();
    }
}
