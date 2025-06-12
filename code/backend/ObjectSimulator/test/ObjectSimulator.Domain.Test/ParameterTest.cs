using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class ParameterTest
{
    private Parameter _parameter = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _testNamespace = new Namespace("TestNamespace");
        var simulatedType = new SimulatedType("int", _testNamespace);
        _parameter = new Parameter("param1", simulatedType);
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherIsNull()
    {
        // Arrange
        Parameter? other = null;

        // Act
        var result = _parameter.Equals(other);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherHasDifferentName()
    {
        // Arrange
        var otherParameter = new Parameter("param2", new SimulatedType("int", _testNamespace));

        // Act
        var result = _parameter.Equals(otherParameter);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnTrue_When_OtherHasSameName()
    {
        // Arrange  
        var name = _parameter.Name ?? throw new ArgumentNullException(nameof(_parameter.Name));
        var otherParameter = new Parameter(name, new SimulatedType("int", _testNamespace));

        // Act  
        var result = _parameter.Equals(otherParameter);

        // Assert  
        result.Should().BeTrue();
    }
}
