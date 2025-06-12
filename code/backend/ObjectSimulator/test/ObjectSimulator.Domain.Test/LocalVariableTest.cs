using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class LocalVariableTest
{
    private LocalVariable _localVariable = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _testNamespace = new Namespace("TestNamespace");
        var simulatedType = new SimulatedType("int", _testNamespace);
        _localVariable = new LocalVariable("var1", simulatedType, simulatedType);
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherIsNull()
    {
        // Arrange
        LocalVariable? other = null;

        // Act
        var result = _localVariable.Equals(other);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherHasDifferentName()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _testNamespace);
        var otherVariable = new LocalVariable("var2", simulatedType, simulatedType);

        // Act
        var result = _localVariable.Equals(otherVariable);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnTrue_When_OtherHasSameName()
    {
        // Arrange
        var name = _localVariable.Name;
        var simulatedType = new SimulatedType("int", _testNamespace);
        var otherVariable = new LocalVariable(name, simulatedType, simulatedType);

        // Act
        var result = _localVariable.Equals(otherVariable);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void LocalVariable_WhenInstanceTypeCannotBeInstantiatedFromReferenceType_ShouldThrowBusinessException()
    {
        // Arrange
        var referenceType = new SimulatedType("int", _testNamespace);
        var instanceType = new SimulatedType("string", _testNamespace);

        // Act
        var act = () => new LocalVariable("var1", referenceType, instanceType);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage(
                $"The instance type '{instanceType.Name}' cannot be instantiated by the reference type '{referenceType.Name}'.");
    }
}
