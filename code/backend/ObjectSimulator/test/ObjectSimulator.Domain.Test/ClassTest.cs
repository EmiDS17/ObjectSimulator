using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class ClassTest
{
    private Class _class = null!;

    [TestInitialize]
    public void Setup()
    {
        var objectClass = new Class("Object", false, false, null);

        _class = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass,
            attributes: null,
            methods: null
        );
    }
    
    [TestMethod]
    public void AddAttribute_ShouldAddAttribute()
    {
        // Arrange
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");
        var simulatedAttribute = new SimulatedAttribute("TestAttribute", simulatedType, accessType);

        // Act
        _class.AddAttribute(simulatedAttribute);

        // Assert
        _class.Attributes.Should().HaveCount(1);
        _class.Attributes[0].Name.Should().Be(simulatedAttribute.Name);
        _class.Attributes[0].SimulatedType.Should().Be(simulatedAttribute.SimulatedType);
        _class.Attributes[0].AccessType.Should().Be(simulatedAttribute.AccessType);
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
        _class.AddMethod(method);

        // Assert
        _class.Methods.Should().HaveCount(1);
        var addedMethod = _class.Methods[0];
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
}
