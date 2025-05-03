using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class SimulatedTypeTest
{
    private SimulatedType _simulatedType = null!;

    [TestInitialize]
    public void Setup()
    {
        _simulatedType = new SimulatedType("TestType");
    }

    [TestMethod]
    public void AddMethod_ShouldAddMethod()
    {
        // Arrange
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");
        var parameter = new Parameter("param1", simulatedType);
        var variable = new LocalVariable("var1", simulatedType);
        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            returnSimulatedType: simulatedType,
            accessType: accessType,
            parameters: [parameter],
            localVariables: [variable],
            innerMethods: null
        );

        // Act
        _simulatedType.AddMethod(method);

        // Assert
        _simulatedType.Methods.Should().HaveCount(1);
        var addedMethod = _simulatedType.Methods[0];
        addedMethod.Name.Should().Be(method.Name);
        addedMethod.IsAbstract.Should().Be(method.IsAbstract);
        addedMethod.IsSealed.Should().Be(method.IsSealed);
        addedMethod.AccessType.Should().Be(method.AccessType);
        addedMethod.Parameters.Should().HaveCount(1);
        addedMethod.Parameters[0].Name.Should().Be(parameter.Name);
        addedMethod.Parameters[0].SimulatedType.Should().Be(parameter.SimulatedType);
        addedMethod.LocalVariables.Should().HaveCount(1);
        addedMethod.LocalVariables[0].Name.Should().Be(variable.Name);
        addedMethod.LocalVariables[0].SimulatedType.Should().Be(variable.SimulatedType);
        addedMethod.InnerMethods.Should().BeEmpty();
    }

    [TestMethod]
    public void GetMethods_ShouldReturnMethods()
    {
        // Arrange
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");
        var parameter = new Parameter("param1", simulatedType);
        var variable = new LocalVariable("var1", simulatedType);
        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            returnSimulatedType: simulatedType,
            accessType: accessType,
            parameters: [parameter],
            localVariables: [variable],
            innerMethods: null
        );

        _simulatedType.AddMethod(method);

        // Act
        var methods = _simulatedType.GetPublicOrProtectedMethods();

        // Assert
        methods.Should().HaveCount(1);
        methods[0].Name.Should().Be(method.Name);
    }

    [TestMethod]
    public void AddMethod_WhenMethodAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var method = new CompositeMethod("TestMethod", false, false, new SimulatedType("void"), new Access("public"),
            null, null, null);
        _simulatedType.AddMethod(method);

        // Act
        var act = () => _simulatedType.AddMethod(method);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Method with the same signature already exists.");
    }

    [TestMethod]
    public void RemoveMethod_ShouldRemoveMethod()
    {
        // Arrange
        var method = new CompositeMethod("TestMethod", false, false, new SimulatedType("void"), new Access("public"),
            null, null, null);
        _simulatedType.AddMethod(method);

        // Act
        _simulatedType.RemoveMethod(method);

        // Assert
        _simulatedType.Methods.Should().HaveCount(0);
    }

    [TestMethod]
    public void RemoveMethod_WhenMethodDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var method = new CompositeMethod("TestMethod", false, false, new SimulatedType("void"), new Access("public"),
            null, null, null);

        // Act
        var act = () => _simulatedType.RemoveMethod(method);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Method not found.");
    }
}
