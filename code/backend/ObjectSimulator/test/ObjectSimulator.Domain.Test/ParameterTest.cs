using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class ParameterTest
{
    private Parameter _parameter = null!;
    
    [TestInitialize]
    public void Setup()
    {
        var simulatedType = new SimulatedType("int");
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
}
