using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class MethodTest
{
    private Method _method = null!;

    [TestInitialize]
    public void Setup()
    {
        var simulatedInt = new SimulatedType("int");
        var simulatedString = new SimulatedType("string");
        var accessType = new Access("public");
        var parameter1 = new Parameter("param1", simulatedInt);
        var parameter2 = new Parameter("param2", simulatedString);

        var parameters = new List<Parameter> { parameter1, parameter2 };

        _method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            returnSimulatedType: simulatedInt,
            accessType: accessType,
            parameters: parameters,
            localVariables: null,
            innerMethods: null
        );
    }
    
    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherIsNull()
    {
        // Arrange
        Method? other = null;

        // Act
        var result = _method.Equals(other);

        // Assert
        result.Should().BeFalse();
    }
}
