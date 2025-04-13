using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class CompositeMethodTest
{
    private CompositeMethod _compositeMethod = null!;

    [TestInitialize]
    public void Setup()
    {
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");

        _compositeMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            returnSimulatedType: simulatedType,
            accessType: accessType,
            parameters: null,
            localVariables: null,
            innerMethods: null
        );
    }

    [TestMethod]
    public void AddInnerMethod_ShouldAddInnerMethod()
    {
        // Arrange
        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("private"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );
        var innerMethodTuple = (Source: "parameterName", Method: innerMethod);

        // Act
        _compositeMethod.AddInnerMethod(innerMethodTuple);

        // Assert
        _compositeMethod.InnerMethods.Should().HaveCount(1);
        _compositeMethod.InnerMethods[0].Source.Should().Be(innerMethodTuple.Source);
        _compositeMethod.InnerMethods[0].Method.Should().Be(innerMethod);
    }
}
