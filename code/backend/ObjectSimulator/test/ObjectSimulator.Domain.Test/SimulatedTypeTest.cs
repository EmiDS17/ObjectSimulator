using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class SimulatedTypeTest
{
    private SimulatedType _simulatedType = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _testNamespace = new Namespace("TestNamespace");
        _simulatedType = new SimulatedType("TestType", _testNamespace);
    }

    [TestMethod]
    public void AddMethod_ShouldAddMethod()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _testNamespace);
        var accessType = new Access("public");
        var parameter = new Parameter("param1", simulatedType);
        var variable = new LocalVariable("var1", simulatedType, simulatedType);
        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: simulatedType,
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
        addedMethod.Parameters[0].ReferenceType.Should().Be(parameter.ReferenceType);
        addedMethod.LocalVariables.Should().HaveCount(1);
        addedMethod.LocalVariables[0].Name.Should().Be(variable.Name);
        addedMethod.LocalVariables[0].ReferenceType.Should().Be(variable.ReferenceType);
        addedMethod.InnerMethods.Should().BeEmpty();
    }

    [TestMethod]
    public void AddMethod_ShouldSetDeclaringTypeToSimulatedType()
    {
        // Arrange
        var method = new CompositeMethod("TestMethod", false, false, false, false, false, null,
            new SimulatedType("void", _testNamespace), new Access("public"));

        // Act
        _simulatedType.AddMethod(method);

        // Assert
        method.DeclaringType.Should().Be(_simulatedType);
        method.DeclaringType.Name.Should().Be(_simulatedType.Name);
    }

    [TestMethod]
    public void GetPublicOrProtectedMethods_ShouldReturnPublicOrProtectedMethods()
    {
        // Arrange
        var publicMethod = new CompositeMethod("PublicMethod", false, false, false, false, false, new SimulatedType("SomeClass", _testNamespace),
            new SimulatedType("void", _testNamespace), new Access("public"));
        var protectedMethod = new CompositeMethod("ProtectedMethod", false, false, false, false, false, new SimulatedType("SomeClass", _testNamespace),
            new SimulatedType("void", _testNamespace), new Access("protected"));
        var privateMethod = new CompositeMethod("PrivateMethod", false, false, false, false, false, new SimulatedType("SomeClass", _testNamespace),
            new SimulatedType("void", _testNamespace), new Access("private"));

        _simulatedType.AddMethod(publicMethod);
        _simulatedType.AddMethod(protectedMethod);
        _simulatedType.AddMethod(privateMethod);

        // Act
        var result = _simulatedType.GetPublicOrProtectedMethods();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(m => m.AccessType.Name.Equals("public"));
        result.Should().Contain(m => m.AccessType.Name.Equals("protected"));
        result.Should().NotContain(m => m.AccessType.Name.Equals("private"));
    }

    [TestMethod]
    public void AddMethod_WhenMethodAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var method = new CompositeMethod("TestMethod", false, false, false, false, false, new SimulatedType("void", _testNamespace),
            new SimulatedType("SomeClass", _testNamespace), new Access("public"));
        _simulatedType.AddMethod(method);

        // Act
        var act = () => _simulatedType.AddMethod(method);

        // Assert
        act.Should().Throw<InvalidResourceException>()
            .WithMessage("Method with the same signature already exists.");
    }

    [TestMethod]
    public void RemoveMethod_ShouldRemoveMethod()
    {
        // Arrange
        var method = new CompositeMethod("TestMethod", false, false, false, false, false, new SimulatedType("void", _testNamespace),
            new SimulatedType("SomeClass", _testNamespace), new Access("public"));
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
        var method = new CompositeMethod("TestMethod", false, false, false, false, false, new SimulatedType("SomeClass", _testNamespace),
            new SimulatedType("void", _testNamespace), new Access("public"));

        // Act
        var act = () => _simulatedType.RemoveMethod(method);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Method not found.");
    }

    [TestMethod]
    public void GetPublicMethods_ShouldReturnPublicMethods()
    {
        // Arrange
        var publicMethod = new CompositeMethod("PublicMethod", false, false, false, false, false, new SimulatedType("SomeClass", _testNamespace),
            new SimulatedType("void", _testNamespace),
            new Access("public"));
        var protectedMethod = new CompositeMethod("ProtectedMethod", false, false, false, false, false, new SimulatedType("SomeClass", _testNamespace),
            new SimulatedType("void", _testNamespace),
            new Access("protected"));
        var privateMethod = new CompositeMethod("PrivateMethod", false, false, false, false, false, new SimulatedType("SomeClass", _testNamespace),
            new SimulatedType("void", _testNamespace),
            new Access("private"));

        _simulatedType.AddMethod(publicMethod);
        _simulatedType.AddMethod(protectedMethod);
        _simulatedType.AddMethod(privateMethod);

        // Act
        var result = _simulatedType.GetPublicMethods();

        // Assert
        result.Should().HaveCount(1);
        result.Should().Contain(publicMethod);
        result.Should().NotContain(protectedMethod);
        result.Should().NotContain(privateMethod);
    }

    [TestMethod]
    public void Equals_WhenOtherIsNull_ShouldReturnFalse()
    {
        // Arrange
        SimulatedType? other = null;

        // Act
        var result = _simulatedType.Equals(other);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_WhenOtherHasSameNameButDifferentNamespace_ShouldReturnFalse()
    {
        // Arrange
        var otherNamespace = new Namespace("OtherNamespace");
        var other = new SimulatedType(_simulatedType.Name, otherNamespace);

        // Act
        var result = _simulatedType.Equals(other);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void Equals_WhenOtherHasSameNameAndNamespace_ShouldReturnTrue()
    {
        // Arrange
        var name = _simulatedType.Name;
        var other = new SimulatedType(name, _testNamespace);

        // Act
        var result = _simulatedType.Equals(other);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenReferenceTypeIsSimulatedType_AndIsEqual_ShouldReturnTrue()
    {
        // Arrange
        var referenceType = new SimulatedType(_simulatedType.Name, _testNamespace);

        // Act
        var result = _simulatedType.CanBeInstantiatedBy(referenceType);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenReferenceTypeIsSimulatedType_AndIsNotEqual_ShouldReturnFalse()
    {
        // Arrange
        var referenceType = new SimulatedType("DifferentType", _testNamespace);

        // Act
        var result = _simulatedType.CanBeInstantiatedBy(referenceType);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenReferenceTypeIsClass_ShouldReturnFalse()
    {
        // Arrange
        var referenceType = new Class("SomeClass", false, false, null, _testNamespace);

        // Act
        var result = _simulatedType.CanBeInstantiatedBy(referenceType);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenReferenceTypeIsInterface_ShouldReturnFalse()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");
        var referenceType = new Interface("SomeInterface", @namespace);

        // Act
        var result = _simulatedType.CanBeInstantiatedBy(referenceType);

        // Assert
        result.Should().BeFalse();
    }
}
