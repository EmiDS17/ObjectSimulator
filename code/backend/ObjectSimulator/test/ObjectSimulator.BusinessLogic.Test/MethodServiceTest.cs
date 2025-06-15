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
    private Mock<IMethodConstructionHelper> _methodConstructionHelperMock = null!;
    private Mock<IMethodFactory> _methodFactoryMock = null!;

    private Class _testClass = null!;
    private Method _testMethod = null!;
    private AddMethodArgs _testAddMethodArgs = null!;
    private SimulatedType _testSimulatedType = null!;
    private Access _testAccess = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>(MockBehavior.Strict);
        _methodRepositoryMock = new Mock<IMethodRepository>(MockBehavior.Strict);
        _methodConstructionHelperMock = new Mock<IMethodConstructionHelper>(MockBehavior.Strict);
        _methodFactoryMock = new Mock<IMethodFactory>(MockBehavior.Strict);
        _methodService = new MethodService(_classRepositoryMock.Object, _methodRepositoryMock.Object,
            _methodConstructionHelperMock.Object, _methodFactoryMock.Object);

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
            declaringSimulatedType: _testClass,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        _testClass.Methods.Add(_testMethod);

        _testAddMethodArgs = new AddMethodArgs(
            methodName: "methodName",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            returnTypeName: "void",
            accessTypeName: "public",
            parameters: null,
            localVariables: null,
            innerMethodCalls: null
        );

        _testSimulatedType = new SimulatedType("void", _testNamespace);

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
    public void AddMethod_ShouldAddMethodToClass()
    {
        // Arrange
        var classId = _testClass.Id;

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodFactoryMock.Setup(mf => mf.CreateMethod(_testClass, _testAddMethodArgs))
            .Returns(new CompositeMethod(
                name: _testAddMethodArgs.MethodName,
                isAbstract: _testAddMethodArgs.IsAbstract,
                isSealed: _testAddMethodArgs.IsSealed, isStatic: _testAddMethodArgs.IsStatic,
                isVirtual: _testAddMethodArgs.IsVirtual, isOverride: _testAddMethodArgs.IsOverride,
                declaringSimulatedType: _testClass,
                returnSimulatedType: _testSimulatedType,
                accessType: _testAccess,
                parameters: [],
                localVariables: [],
                innerMethods: []
            )).Verifiable();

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
        addedMethod.IsStatic.Should().Be(_testAddMethodArgs.IsStatic);
        addedMethod.IsVirtual.Should().Be(_testAddMethodArgs.IsVirtual);
        addedMethod.IsOverride.Should().Be(_testAddMethodArgs.IsOverride);
        addedMethod.ReturnType.Should().Be(_testSimulatedType);
        addedMethod.AccessType.Should().Be(_testAccess);
        _classRepositoryMock.VerifyAll();
        _methodFactoryMock.VerifyAll();
    }

    #endregion

    #region AddParameter

    [TestMethod]
    public void AddParameter_ValidInput_ShouldNotThrow()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var parameterName = "param1";
        var simulatedTypeName = "SimulatedType1";
        var addParameterArgs = new AddParameterArgs(parameterName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodConstructionHelperMock.Setup(mch =>
                mch.AddParameters(_testMethod, new List<AddParameterArgs> { addParameterArgs }))
            .Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddParameter(methodId, addParameterArgs);

        // Assert
        act.Should().NotThrow();
        _methodRepositoryMock.VerifyAll();
        _methodConstructionHelperMock.VerifyAll();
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

    #endregion

    #region AddLocalVariable

    [TestMethod]
    public void AddLocalVariable_ValidInput_ShouldNotThrow()
    {
        // Arrange
        var methodId = _testMethod.Id;
        var localVariableName = "localVar1";
        var simulatedTypeName = "SimulatedType1";
        var addLocalVariableArgs = new AddLocalVariableArgs(localVariableName, simulatedTypeName, simulatedTypeName);

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodConstructionHelperMock.Setup(mch =>
                mch.AddLocalVariables(_testMethod, new List<AddLocalVariableArgs> { addLocalVariableArgs }))
            .Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _methodService.AddLocalVariable(methodId, addLocalVariableArgs);

        // Assert
        act.Should().NotThrow();
        _methodRepositoryMock.VerifyAll();
        _methodConstructionHelperMock.VerifyAll();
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
            callerName: "this", parameterInstances: []);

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
            callerName: callerName, parameterInstances: []);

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
            callerName: callerName, parameterInstances: []);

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
    public void AddInnerMethodCall_ValidInput_AddsInnerMethodCall()
    {
        // Arrange
        var classId = _testClass.Id;
        var methodId = _testMethod.Id;

        var innerMethodId = _testMethod.Id;
        var callerName = "this";
        var args = new AddInnerMethodCallArgs(
            innerMethodId: innerMethodId,
            callerName: callerName, parameterInstances: []);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        _methodConstructionHelperMock.Setup(mch =>
                mch.AddInnerMethodCalls(_testClass, _testMethod, new List<AddInnerMethodCallArgs> { args }))
            .Verifiable();

        // Act
        var act = () => _methodService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _methodConstructionHelperMock.Verify();
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    #endregion
}
