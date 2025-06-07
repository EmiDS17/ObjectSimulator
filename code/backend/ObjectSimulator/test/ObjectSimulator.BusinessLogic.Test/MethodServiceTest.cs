using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class MethodServiceTest
{
    private IMethodService _methodService = null!;
    private Mock<IClassRepository> _classRepositoryMock = null!;
    private Mock<IMethodRepository> _methodRepositoryMock = null!;
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepositoryMock = null!;
    private Mock<IAccessTypeRepository> _accessRepositoryMock = null!;
    private Mock<IMethodReachabilityValidator> _methodReachabilityValidatorMock = null!;

    private Class _testClass = null!;
    private Method _testMethod = null!;
    private AddMethodArgs _testAddMethodArgs = null!;
    private SimulatedType _testSimulatedType = null!;
    private Access _testAccess = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>(MockBehavior.Strict);
        _methodRepositoryMock = new Mock<IMethodRepository>(MockBehavior.Strict);
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _accessRepositoryMock = new Mock<IAccessTypeRepository>(MockBehavior.Strict);
        _methodReachabilityValidatorMock = new Mock<IMethodReachabilityValidator>(MockBehavior.Strict);
        _methodService = new MethodService(_classRepositoryMock.Object, _methodRepositoryMock.Object,
            _simulatedTypeRepositoryMock.Object, _accessRepositoryMock.Object, _methodReachabilityValidatorMock.Object);

        var objectClass = new Class("Object", false, false, null);

        _testClass = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass
        );

        _testMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: _testClass,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        _testClass.Methods.Add(_testMethod);

        _testAddMethodArgs = new AddMethodArgs(
            methodName: "methodName",
            isAbstract: false,
            isSealed: false,
            returnTypeName: "void",
            accessTypeName: "public",
            parameters: null,
            localVariables: null,
            innerMethodCalls: null
        );

        _testSimulatedType = new SimulatedType("void");

        _testAccess = new Access("public");
    }

    #region AddMethod

    [TestMethod]
    public void AddMethod_WhenClassDoesNotExist_ThrowsException()
    {
        // Arrange
        var classId = 999;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _methodService.AddMethod(classId, _testAddMethodArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Class not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddMethod_WhenReturnTypeDoesNotExist_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testAddMethodArgs.ReturnTypeName))
            .Returns((SimulatedType?)null).Verifiable();

        // Act
        var act = () => _methodService.AddMethod(classId, _testAddMethodArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{_testAddMethodArgs.ReturnTypeName}' not found.");
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddMethod_WhenAccessTypeDoesNotExist_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testAddMethodArgs.ReturnTypeName))
            .Returns(_testSimulatedType).Verifiable();

        _accessRepositoryMock.Setup(a => a.GetAccessByName(_testAddMethodArgs.AccessTypeName))
            .Returns((Access?)null).Verifiable();

        // Act
        var act = () => _methodService.AddMethod(classId, _testAddMethodArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Access type '{_testAddMethodArgs.AccessTypeName}' not found.");
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddMethod_ShouldAddMethodToClass()
    {
        // Arrange
        var classId = _testClass.Id;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testAddMethodArgs.ReturnTypeName))
            .Returns(_testSimulatedType).Verifiable();

        _accessRepositoryMock.Setup(a => a.GetAccessByName(_testAddMethodArgs.AccessTypeName))
            .Returns(_testAccess).Verifiable();

        _classRepositoryMock.Setup(c => c.Update(_testClass)).Verifiable();

        // Act
        var act = () => _methodService.AddMethod(classId, _testAddMethodArgs);

        // Assert
        act.Should().NotThrow();
        _testClass.Methods.Should().HaveCount(2);
        var addedMethod = _testClass.Methods[1];
        addedMethod.Name.Should().Be(_testAddMethodArgs.MethodName);
        addedMethod.IsAbstract.Should().Be(_testAddMethodArgs.IsAbstract);
        addedMethod.IsSealed.Should().Be(_testAddMethodArgs.IsSealed);
        addedMethod.ReturnType.Should().Be(_testSimulatedType);
        addedMethod.AccessType.Should().Be(_testAccess);
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddMethod_ShouldAddParametersToMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var parameterName = "param1";
        var parameterName2 = "param2";

        var simulatedTypeName = "SimulatedType1";
        var parameterSimulatedType = new SimulatedType(simulatedTypeName);

        _testAddMethodArgs.Parameters.Add(new AddParameterArgs(parameterName, simulatedTypeName));
        _testAddMethodArgs.Parameters.Add(new AddParameterArgs(parameterName2, simulatedTypeName));

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testAddMethodArgs.ReturnTypeName))
            .Returns(_testSimulatedType).Verifiable();

        _accessRepositoryMock.Setup(a => a.GetAccessByName(_testAddMethodArgs.AccessTypeName))
            .Returns(_testAccess).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(parameterSimulatedType).Verifiable();

        _classRepositoryMock.Setup(c => c.Update(_testClass)).Verifiable();

        // Act
        var act = () => _methodService.AddMethod(classId, _testAddMethodArgs);

        // Assert
        act.Should().NotThrow();
        _testClass.Methods.Should().HaveCount(2);
        var addedMethod = _testClass.Methods[1];
        addedMethod.Parameters.Should().HaveCount(2);
        var addedParameter = addedMethod.Parameters[0];
        addedParameter.Name.Should().Be(parameterName);
        addedParameter.SimulatedType.Should().Be(parameterSimulatedType);
        var addedParameter2 = addedMethod.Parameters[1];
        addedParameter2.Name.Should().Be(parameterName2);
        addedParameter2.SimulatedType.Should().Be(parameterSimulatedType);
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddMethod_ShouldAddLocalVariablesToMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var localVariableName = "localVar1";
        var localVariableName2 = "localVar2";

        var simulatedTypeName = "SimulatedType1";
        var localVariableSimulatedType = new SimulatedType(simulatedTypeName);

        _testAddMethodArgs.LocalVariables.Add(new AddLocalVariableArgs(localVariableName, simulatedTypeName,
            simulatedTypeName));
        _testAddMethodArgs.LocalVariables.Add(new AddLocalVariableArgs(localVariableName2, simulatedTypeName,
            simulatedTypeName));

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testAddMethodArgs.ReturnTypeName))
            .Returns(_testSimulatedType).Verifiable();

        _accessRepositoryMock.Setup(a => a.GetAccessByName(_testAddMethodArgs.AccessTypeName))
            .Returns(_testAccess).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(localVariableSimulatedType).Verifiable();

        _classRepositoryMock.Setup(c => c.Update(_testClass)).Verifiable();

        // Act
        var act = () => _methodService.AddMethod(classId, _testAddMethodArgs);

        // Assert
        act.Should().NotThrow();
        _testClass.Methods.Should().HaveCount(2);
        var addedMethod = _testClass.Methods[1];
        addedMethod.LocalVariables.Should().HaveCount(2);
        var addedLocalVariable = addedMethod.LocalVariables[0];
        addedLocalVariable.Name.Should().Be(localVariableName);
        addedLocalVariable.ReferenceType.Should().Be(localVariableSimulatedType);
        var addedLocalVariable2 = addedMethod.LocalVariables[1];
        addedLocalVariable2.Name.Should().Be(localVariableName2);
        addedLocalVariable2.ReferenceType.Should().Be(localVariableSimulatedType);
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddMethod_ShouldAddInnerMethodsToMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var innerMethodId = _testMethod.Id;

        _testAddMethodArgs.InnerMethodCalls.Add(new AddInnerMethodCallArgs(innerMethodId, "this"));
        _testAddMethodArgs.InnerMethodCalls.Add(new AddInnerMethodCallArgs(innerMethodId, "this"));

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testAddMethodArgs.ReturnTypeName))
            .Returns(_testSimulatedType).Verifiable();

        _accessRepositoryMock.Setup(a => a.GetAccessByName(_testAddMethodArgs.AccessTypeName))
            .Returns(_testAccess).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(_testMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv =>
                mv.IsReachable(_testClass, It.Is<Method>(m => m.Name == "methodName"), _testMethod))
            .Returns(true).Verifiable();

        _classRepositoryMock.Setup(c => c.Update(_testClass)).Verifiable();

        // Act
        var act = () => _methodService.AddMethod(classId, _testAddMethodArgs);

        // Assert
        act.Should().NotThrow();
        _testClass.Methods.Should().HaveCount(2);
        var addedMethod = _testClass.Methods[1];
        addedMethod.InnerMethods.Should().HaveCount(2);
        var addedInnerMethod = addedMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(_testMethod);
        addedInnerMethod.Source.Should().Be("this");
        var addedInnerMethod2 = addedMethod.InnerMethods[1];
        addedInnerMethod2.InnerMethod.Should().Be(_testMethod);
        addedInnerMethod2.Source.Should().Be("this");
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _methodReachabilityValidatorMock.VerifyAll();
    }

    #endregion

    #region AddParameter

    [TestMethod]
    public void AddParameter_ValidInput_AddsParameter()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var simulatedType = new SimulatedType(simulatedTypeName);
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
        act.Should().Throw<ResourceNotFoundException>()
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
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{simulatedTypeName}' not found.");
        _methodRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    #endregion

    #region AddLocalVariable

    [TestMethod]
    public void AddLocalVariable_ValidInput_AddsLocalVariable()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var simulatedType = new SimulatedType(simulatedTypeName);
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, simulatedTypeName);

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
        addedLocalVariable.ReferenceType.Should().Be(simulatedType);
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
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _methodService.AddLocalVariable(methodId, addLocalVariableArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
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
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _methodService.AddLocalVariable(methodId, addLocalVariableArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{simulatedTypeName}' not found.");
        _methodRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddLocalVariable_WhenInstanceTypeNotFound_ThrowsException()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var instanceTypeName = "InstanceType";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, instanceTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(simulatedTypeName))
            .Returns(new SimulatedType(simulatedTypeName)).Verifiable();
        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(instanceTypeName))
            .Returns((SimulatedType?)null).Verifiable();

        // Act
        var act = () => _methodService.AddLocalVariable(methodId, addLocalVariableArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{instanceTypeName}' not found.");
        _methodRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    #endregion

    #region RemoveMethod

    [TestMethod]
    public void RemoveMethod_ValidInput_RemovesMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.CheckIfIsUsed(methodId))
            .Returns(false).Verifiable();

        _methodRepositoryMock.Setup(m => m.Delete(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().NotThrow();
        _testClass.Methods.Should().HaveCount(0);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RemoveMethod_WhenClassNotFound_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _methodService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Class not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RemoveMethod_WhenMethodNotFound_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _methodService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Method not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RemoveMethod_WhenMethodIsUsed_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;
        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.CheckIfIsUsed(methodId))
            .Returns(true).Verifiable();

        // Act
        var act = () => _methodService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Method is being used and cannot be removed.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RemoveMethod_WhenMethodDoesNotBelongToClass_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = 999;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(new CompositeMethod()).Verifiable();

        _methodRepositoryMock.Setup(m => m.CheckIfIsUsed(methodId))
            .Returns(false).Verifiable();

        // Act
        var act = () => _methodService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("This method does not belong to this class.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    #endregion

    #region AddInnerMethod

    [TestMethod]
    public void AddInnerMethod_WhenClassDoesNotExist_ThrowsException()
    {
        // Arrange
        var classId = 999;
        var methodId = 1;
        var args = new AddInnerMethodCallArgs(
            innerMethodId: _testMethod.Id,
            callerName: "this");

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Class not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenMethodDoesNotExist_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = 9999;

        var innerMethodId = _testMethod.Id;
        var callerName = "caller";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Method not found.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenMethodDoesNotBelongToClass_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        _testClass.RemoveMethod(_testMethod);

        var innerMethodId = 9999;
        var callerName = "caller";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("This method does not belong to this class.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodDoesNotExist_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = 9999;
        var callerName = "caller";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Inner method not found.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsSameMethod_AddsInnerMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = _testMethod.Id;
        var callerName = "this";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(_testMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, _testMethod))
            .Returns(true).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(_testMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _methodReachabilityValidatorMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodBelongsToMethodClass_AddsInnerMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = 9999;
        var callerName = "this";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        ) { Id = innerMethodId };

        _testClass.AddMethod(innerMethod);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, innerMethod))
            .Returns(true).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _methodReachabilityValidatorMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenMethodBelongsToClassHierarchy_And_IsPublicOrProtected_AddsInnerMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = 9999;
        var callerName = "this";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        ) { Id = innerMethodId };

        _testClass.BaseClass!.AddMethod(innerMethod);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, innerMethod))
            .Returns(true).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _methodReachabilityValidatorMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsFromClassAttribute_And_IsPublic_AddsInnerMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = 9999;
        var callerName = "Attribute1";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        ) { Id = innerMethodId };

        var attributeClass = new Class(
            name: "AttributeClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null
        );

        attributeClass.AddMethod(innerMethod);

        var attribute = new SimulatedAttribute(
            name: "Attribute1",
            accessType: new Access("public"),
            referenceType: attributeClass,
            instanceType: attributeClass
        );

        _testClass.AddAttribute(attribute);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, innerMethod))
            .Returns(true).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _methodReachabilityValidatorMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsFromMethodParameter_And_IsPublic_AddsInnerMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = 9999;
        var callerName = "parameter1";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        ) { Id = innerMethodId };

        var parameterClass = new Class(
            name: "ParameterClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null
        );

        var parameter = new Parameter(
            name: "parameter1",
            simulatedType: parameterClass
        );

        parameterClass.AddMethod(innerMethod);
        _testMethod.AddParameter(parameter);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, innerMethod))
            .Returns(true).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _methodReachabilityValidatorMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsFromMethodLocalVariable_And_IsPublic_AddsInnerMethod()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = 9999;
        var callerName = "localVariable1";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        ) { Id = innerMethodId };

        var localVariableClass = new Class(
            name: "LocalVariableClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null
        );

        var localVariable = new LocalVariable(
            name: "localVariable1",
            referenceType: localVariableClass,
            instanceType: localVariableClass
        );

        localVariableClass.AddMethod(innerMethod);
        _testMethod.AddLocalVariable(localVariable);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, innerMethod))
            .Returns(true).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _methodReachabilityValidatorMock.VerifyAll();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsNotReachable_ThrowsException()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = 9999;
        var callerName = "base";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName
        );

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("private"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        ) { Id = innerMethodId };

        _testClass.BaseClass!.AddMethod(innerMethod);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodReachabilityValidatorMock.Setup(mv => mv.IsReachable(_testClass, _testMethod, innerMethod))
            .Returns(false).Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("This method call is not reachable from the current method.");
    }

    #endregion
}
