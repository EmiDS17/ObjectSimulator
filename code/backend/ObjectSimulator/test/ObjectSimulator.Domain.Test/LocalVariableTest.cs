using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class LocalVariableTest
{
    private LocalVariable _localVariable = null!;

    [TestInitialize]
    public void Setup()
    {
        var simulatedType = new SimulatedType("int");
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
        var simulatedType = new SimulatedType("int");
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
        var simulatedType = new SimulatedType("int");
        var otherVariable = new LocalVariable(name, simulatedType, simulatedType);

        // Act
        var result = _localVariable.Equals(otherVariable);

        // Assert
        result.Should().BeTrue();
    }
}
