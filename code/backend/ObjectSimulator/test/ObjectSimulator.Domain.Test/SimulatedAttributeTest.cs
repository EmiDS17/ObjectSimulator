using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class SimulatedAttributeTest
{
    private SimulatedAttribute _simulatedAttribute = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _testNamespace = new Namespace("TestNamespace");
        var simulatedType = new SimulatedType("int", _testNamespace);
        var accessType = new Access("public");
        _simulatedAttribute = new SimulatedAttribute("TestAttribute", false, accessType, simulatedType, simulatedType);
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
        var simulatedType = new SimulatedType("int", _testNamespace);
        var accessType = new Access("private");
        var otherSimulatedAttribute =
            new SimulatedAttribute("OtherAttribute", false, accessType, simulatedType, simulatedType);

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
        var simulatedType = new SimulatedType("int", _testNamespace);
        var accessType = new Access("private");
        var otherSimulatedAttribute =
            new SimulatedAttribute(name, false, accessType, simulatedType, simulatedType);

        // Act
        var result = _simulatedAttribute.Equals(otherSimulatedAttribute);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void Attribute_WhenInstanceTypeCannotBeInstantiatedFromReferenceType_ShouldThrowBusinessException()
    {
        // Arrange
        var accessType = new Access("public");
        var referenceType = new SimulatedType("string", _testNamespace);
        var instanceType = new Class("TestInstanceType", false, false, null, _testNamespace);

        // Act
        var act = () => new SimulatedAttribute("TestAttribute", false, accessType, referenceType, instanceType);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"The instance type '{instanceType.Name}' cannot be instantiated by the reference type '{referenceType.Name}'.");
    }
}
