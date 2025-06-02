using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class SimulatedAttributeTest
{
    private SimulatedAttribute _simulatedAttribute = null!;

    [TestInitialize]
    public void Setup()
    {
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");
        _simulatedAttribute = new SimulatedAttribute("TestAttribute", accessType, simulatedType, simulatedType);
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherIsNull()
    {
        // Arrange
        SimulatedAttribute? other = null;

        // Act
        var result = _simulatedAttribute.Equals(other);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherHasDifferentName()
    {
        // Arrange
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("private");
        var otherSimulatedAttribute =
            new SimulatedAttribute("OtherAttribute", accessType, simulatedType, simulatedType);

        // Act
        var result = _simulatedAttribute.Equals(otherSimulatedAttribute);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnTrue_When_OtherHasSameName()
    {
        // Arrange
        var name = _simulatedAttribute.Name;
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("private");
        var otherSimulatedAttribute =
            new SimulatedAttribute(name, accessType, simulatedType, simulatedType);

        // Act
        var result = _simulatedAttribute.Equals(otherSimulatedAttribute);

        // Assert
        result.Should().BeTrue();
    }
}
