using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class MethodTest
{
    private Method _method = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _testNamespace = new Namespace("TestNamespace");
        var simulatedInt = new SimulatedType("int", _testNamespace);
        var simulatedString = new SimulatedType("string", _testNamespace);
        var accessType = new Access("public");
        var parameter1 = new Parameter("param1", simulatedInt);
        var parameter2 = new Parameter("param2", simulatedString);

        var parameters = new List<Parameter> { parameter1, parameter2 };

        _method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: simulatedString,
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

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherHasDifferentName()
    {
        // Arrange
        var otherMethod = new CompositeMethod(
            name: "DifferentName",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: new SimulatedType("string", _testNamespace),
            returnSimulatedType: new SimulatedType("int", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        // Act
        var result = _method.Equals(otherMethod);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherHasDifferentAmountOfParameters()
    {
        // Arrange
        var otherMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: new SimulatedType("string", _testNamespace),
            returnSimulatedType: new SimulatedType("int", _testNamespace),
            accessType: new Access("public"),
            parameters: [new Parameter("param1", new SimulatedType("int", _testNamespace))],
            localVariables: null,
            innerMethods: null
        );

        // Act
        var result = _method.Equals(otherMethod);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnFalse_When_OtherHasDifferentOrderOfParametersBasedOnType()
    {
        // Arrange
        var param1 = _method.Parameters[0];
        var param2 = _method.Parameters[1];

        var otherMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: new SimulatedType("string", _testNamespace),
            returnSimulatedType: new SimulatedType("int", _testNamespace),
            accessType: new Access("public"),
            parameters: [param2, param1],
            localVariables: null,
            innerMethods: null
        );

        // Act
        var result = _method.Equals(otherMethod);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_ShouldReturnTrue_When_ConditionsAreMet()
    {
        // Arrange
        var name = _method.Name;
        var otherMethod = new CompositeMethod(
            name: name,
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: new SimulatedType("string", _testNamespace),
            returnSimulatedType: new SimulatedType("int", _testNamespace),
            accessType: new Access("public"),
            parameters: _method.Parameters,
            localVariables: null,
            innerMethods: null
        );

        // Act
        var result = _method.Equals(otherMethod);

        // Assert
        result.Should().BeTrue();
    }
}
