using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class MethodFactoryTest
{
    private IMethodFactory _methodFactory = null!;
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepositoryMock = null!;
    private Mock<IAccessTypeRepository> _accessRepositoryMock = null!;
    private Mock<IMethodConstructionHelper> _methodConstructionHelperMock = null!;

    private AddMethodArgs _testMethodArgs = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _accessRepositoryMock = new Mock<IAccessTypeRepository>(MockBehavior.Strict);
        _methodConstructionHelperMock = new Mock<IMethodConstructionHelper>(MockBehavior.Strict);
        _methodFactory = new MethodFactory(
            _simulatedTypeRepositoryMock.Object,
            _accessRepositoryMock.Object,
            _methodConstructionHelperMock.Object
        );

        _testMethodArgs = new AddMethodArgs(
            methodName: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            returnTypeName: "void",
            accessTypeName: "public",
            parameters: [], localVariables: [], innerMethodCalls: []);

        _testNamespace = new Namespace("TestNamespace");
    }

    [TestMethod]
    public void CreateMethod_ShouldReturnNewMethod_WhenValidArgsProvided()
    {
        // Arrange
        var simulatedType = new SimulatedType(_testMethodArgs.ReturnTypeName, _testNamespace);
        var accessType = new Access(_testMethodArgs.AccessTypeName);
        var declaringClass = new Class("declaringClass", false, false, null, _testNamespace);

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testMethodArgs.ReturnTypeName))
            .Returns(simulatedType).Verifiable();

        _accessRepositoryMock.Setup(a => a.GetAccessByName(_testMethodArgs.AccessTypeName))
            .Returns(accessType).Verifiable();

        _methodConstructionHelperMock.Setup(m =>
            m.AddParameters(It.Is<Method>(mm => mm.Name == _testMethodArgs.MethodName), new List<AddParameterArgs>()));

        _methodConstructionHelperMock.Setup(m =>
            m.AddLocalVariables(It.Is<Method>(mm => mm.Name == _testMethodArgs.MethodName),
                new List<AddLocalVariableArgs>()));

        _methodConstructionHelperMock.Setup(m =>
            m.AddInnerMethodCalls(declaringClass, It.Is<Method>(mm => mm.Name == _testMethodArgs.MethodName),
                new List<AddInnerMethodCallArgs>()));

        // Act
        var method = _methodFactory.CreateMethod(declaringClass, _testMethodArgs);

        // Assert
        method.Should().NotBeNull();
        method.Name.Should().Be(_testMethodArgs.MethodName);
        method.ReturnType.Name.Should().Be(_testMethodArgs.ReturnTypeName);
        method.AccessType.Name.Should().Be(_testMethodArgs.AccessTypeName);
        method.IsAbstract.Should().BeFalse();
        method.IsSealed.Should().BeFalse();
        method.IsStatic.Should().BeFalse();
        method.IsVirtual.Should().BeFalse();
        method.IsOverride.Should().BeFalse();
        method.Parameters.Should().BeEmpty();
        method.LocalVariables.Should().BeEmpty();
        method.InnerMethods.Should().BeEmpty();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessRepositoryMock.VerifyAll();
        _methodConstructionHelperMock.VerifyAll();
    }


    [TestMethod]
    public void CreateMethod_WhenReturnTypeDoesNotExist_ThrowsException()
    {
        // Arrange
        var declaringClass = new Class("declaringClass", false, false, null, _testNamespace);

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testMethodArgs.ReturnTypeName))
            .Returns((SimulatedType?)null).Verifiable();

        // Act
        var act = () => _methodFactory.CreateMethod(declaringClass, _testMethodArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{_testMethodArgs.ReturnTypeName}' not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateMethod_WhenAccessTypeDoesNotExist_ThrowsException()
    {
        // Arrange
        var simulatedType = new SimulatedType("void", _testNamespace);
        var declaringClass = new Class("declaringClass", false, false, null, _testNamespace);

        _simulatedTypeRepositoryMock.Setup(s => s.GetByName(_testMethodArgs.ReturnTypeName))
            .Returns(simulatedType).Verifiable();

        _accessRepositoryMock.Setup(a => a.GetAccessByName(_testMethodArgs.AccessTypeName))
            .Returns((Access?)null).Verifiable();

        // Act
        var act = () => _methodFactory.CreateMethod(declaringClass, _testMethodArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Access type '{_testMethodArgs.AccessTypeName}' not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessRepositoryMock.VerifyAll();
    }
}
