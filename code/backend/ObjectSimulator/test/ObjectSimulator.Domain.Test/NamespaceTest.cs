using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class NamespaceTest
{
    [TestMethod]
    public void AddSimulatedType_WhenTypeAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var namespaceObj = new Namespace("TestNamespace");
        var simulatedType = new SimulatedType("TestType", namespaceObj);
        namespaceObj.SimulatedTypes.Add(simulatedType);

        // Act
        Action act = () => namespaceObj.AddSimulatedType(new SimulatedType("TestType", namespaceObj));
        
        // Assert
        act.Should().Throw<InvalidResourceException>()
            .WithMessage($"A type with the name '{simulatedType.Name}' already exists in this namespace.");
    }
}
