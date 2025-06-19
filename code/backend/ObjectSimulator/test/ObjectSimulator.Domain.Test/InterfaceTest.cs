using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class InterfaceTest
{
    private Interface _interface = null!;
    private Namespace _namespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _namespace = new Namespace("TestNamespace");
        _interface = new Interface("TestInterface", _namespace);
    }

    [TestMethod]
    public void CanBeInstantiatedBy_ShouldThrowBusinessException()
    {
        // Arrange
        var simulatedType = new SimulatedType("SimulatedType", _namespace);

        // Act
        var act = () => _interface.CanBeInstantiatedBy(simulatedType);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Interfaces cannot be instantiated.");
    }
}
