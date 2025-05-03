using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ClassServiceTest
{
    private IClassService _classService = null!;
    private Mock<IClassRepository> _classRepositoryMock = null!;
    private Mock<IMethodRepository> _methodRepositoryMock = null!;

    private Class _testClass = null!;
    private Method _testMethod = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>(MockBehavior.Strict);
        _methodRepositoryMock = new Mock<IMethodRepository>(MockBehavior.Strict);
        _classService = new ClassService(_classRepositoryMock.Object, _methodRepositoryMock.Object);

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
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        _testClass.AddMethod(_testMethod);
    }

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

        _classRepositoryMock.Setup(c => c.Update(_testClass)).Verifiable();

        // Act
        var act = () => _classService.RemoveMethod(classId, methodId);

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
        var act = () => _classService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<ArgumentException>()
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
        var act = () => _classService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<ArgumentException>()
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
        var act = () => _classService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<InvalidOperationException>()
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
        var act = () => _classService.RemoveMethod(classId, methodId);

        // Assert
        act.Should().Throw<InvalidOperationException>()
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
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<ArgumentException>()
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
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<ArgumentException>()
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
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<InvalidOperationException>()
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
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().Throw<ArgumentException>()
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

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(_testMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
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

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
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

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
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
            simulatedType: attributeClass,
            accessType: new Access("public")
        );

        _testClass.AddAttribute(attribute);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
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

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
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
            simulatedType: localVariableClass
        );

        localVariableClass.AddMethod(innerMethod);
        _testMethod.AddLocalVariable(localVariable);

        _classRepositoryMock.Setup(c => c.GetById(classId))
            .Returns(_testClass).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(methodId))
            .Returns(_testMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.GetById(innerMethodId))
            .Returns(innerMethod).Verifiable();

        _methodRepositoryMock.Setup(m => m.Update(_testMethod)).Verifiable();

        // Act
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);

        // Assert
        act.Should().NotThrow();
        _testMethod.InnerMethods.Should().HaveCount(1);
        var addedInnerMethod = _testMethod.InnerMethods[0];
        addedInnerMethod.InnerMethod.Should().Be(innerMethod);
        addedInnerMethod.Source.Should().Be(callerName);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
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
        
        // Act
        var act = () => _classService.AddInnerMethodCall(classId, methodId, args);
        
        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("This method call is not reachable from the current method.");
    }

    #endregion
}
