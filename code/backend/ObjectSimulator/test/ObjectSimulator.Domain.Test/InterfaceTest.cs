using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class InterfaceTest
{
    private Interface _interface = null!;

    [TestInitialize]
    public void Setup()
    {
        _interface = new Interface("TestInterface");
    }

    [TestMethod]
    public void CanBeInstantiatedBy_ShouldThrowBusinessException()
    {
        // Arrange
        var simulatedType = new SimulatedType("SimulatedType");

        // Act
        var act = () => _interface.CanBeInstantiatedBy(simulatedType);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Interfaces cannot be instantiated.");
    }
}
