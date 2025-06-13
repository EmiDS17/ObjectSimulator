using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class ClassTest
{
    private Class _class = null!;
    private Namespace _namespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _namespace = new Namespace("TestNamespace");

        var objectClass = new Class("Object", false, false, null, _namespace);

        _class = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass,
            @namespace: _namespace
        );
    }

    [TestMethod]
    public void AddAttribute_ShouldAddAttribute()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");
        var simulatedAttribute = new SimulatedAttribute("TestAttribute", false, accessType, simulatedType, simulatedType);

        // Act
        _class.AddAttribute(simulatedAttribute);

        // Assert
        _class.Attributes.Should().HaveCount(1);
        _class.Attributes[0].Name.Should().Be(simulatedAttribute.Name);
        _class.Attributes[0].ReferenceType.Should().Be(simulatedAttribute.ReferenceType);
        _class.Attributes[0].AccessType.Should().Be(simulatedAttribute.AccessType);
    }

    [TestMethod]
    public void BaseClass_CannotBeSealed()
    {
        // Arrange
        var objectClass = new Class("Object", false, true, null, _namespace);

        // Act
        var act = () => new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass,
            @namespace: _namespace
        );

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot inherit from a sealed class.");
    }

    [TestMethod]
    public void SetBaseClass_CannotBeSealed()
    {
        // Arrange
        var objectClass = new Class("Object", false, true, null, _namespace);
        var testClass = new Class("TestClass", false, false, null, _namespace);

        // Act
        var act = () => testClass.BaseClass = objectClass;

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot inherit from a sealed class.");
    }

    [TestMethod]
    public void Class_CannotBeAbstractAndSealed()
    {
        // Act
        var act = () => new Class(
            name: "TestClass",
            isAbstract: true,
            isSealed: true,
            baseClass: null,
            @namespace: _namespace
        );

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A class cannot be both abstract and sealed.");
    }

    [TestMethod]
    public void SetAbstractTrue_WhenSealed_ShouldThrowException()
    {
        // Arrange
        var testClass = new Class("TestClass", false, true, null, _namespace);

        // Act
        var act = () => testClass.IsAbstract = true;

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A class cannot be both abstract and sealed.");
    }

    [TestMethod]
    public void SetSealedTrue_WhenAbstract_ShouldThrowException()
    {
        // Arrange
        var testClass = new Class("TestClass", true, false, null, _namespace);

        // Act
        var act = () => testClass.IsSealed = true;

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A class cannot be both abstract and sealed.");
    }

    [TestMethod]
    public void AddAbstractMethod_ShouldSetIsAbstractTrue()
    {
        // Arrange
        var method = new CompositeMethod(
            "TestMethod",
            true,
            false, false, false, false,
            new SimulatedType("Class", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));

        // Act
        _class.AddMethod(method);

        // Assert
        _class.Methods.Should().HaveCount(1);
        _class.IsAbstract.Should().BeTrue();
    }

    [TestMethod]
    public void AddAbstractMethod_WhenClassIsSealed_ShouldThrowException()
    {
        // Arrange
        var method = new CompositeMethod(
            "TestMethod",
            true,
            false, false, false, false,
            new SimulatedType("Class", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));

        _class.IsSealed = true;

        // Act
        var act = () => _class.AddMethod(method);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A class cannot be both abstract and sealed.");
    }

    [TestMethod]
    public void AddMethod_CannotOverrideSealedMethod()
    {
        // Arrange
        var baseBaseClass = new Class("BaseClass", false, false, null, _namespace);
        var baseBaseMethod = new CompositeMethod("BaseMethod", false, false, false, false, false, new SimulatedType("Class", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));
        baseBaseClass.AddMethod(baseBaseMethod);

        var baseClass = new Class("BaseClass", false, false, baseBaseClass, _namespace);
        var baseMethod = new CompositeMethod("BaseMethod", false, true, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));
        baseClass.AddMethod(baseMethod);
        _class.BaseClass = baseClass;

        var method = new CompositeMethod("BaseMethod", false, false, false, false, false, new SimulatedType("Class2", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));

        // Act
        var act = () => _class.AddMethod(method);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot override a sealed method.");
    }

    [TestMethod]
    public void GetPublicOrProtectedMethods_ShouldReturnOwnAndBaseClassMethods()
    {
        // Arrange
        var baseMethod = new CompositeMethod("BaseMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));

        var baseClass = new Class("BaseClass", false, false, null, _namespace);
        baseClass.AddMethod(baseMethod);
        _class.BaseClass = baseClass;
        var method = new CompositeMethod("TestMethod", false, false, false, false, false, new SimulatedType("Class2", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));
        _class.AddMethod(method);

        // Act
        var methods = _class.GetPublicOrProtectedMethods();

        // Assert
        methods.Should().HaveCount(2);
        methods.Should().Contain(m => m.Name == "BaseMethod");
        methods.Should().Contain(m => m.Name == "TestMethod");
    }

    [TestMethod]
    public void GetPublicOrProtectedMethods_ShouldReturnOwn_Overriden_AndBaseClassMethods()
    {
        // Arrange
        var baseMethod = new CompositeMethod("BaseMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));

        var baseNotOverridenMethod = new CompositeMethod("BaseMethod2", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));

        var baseClass = new Class("BaseClass", false, false, null, _namespace);
        baseClass.AddMethod(baseMethod);
        baseClass.AddMethod(baseNotOverridenMethod);
        _class.BaseClass = baseClass;

        var ownMethod = new CompositeMethod("TestMethod", false, false, false, false, false, new SimulatedType("Class", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));

        var overridenMethod = new CompositeMethod("BaseMethod", false, false, false, false, false, new SimulatedType("Class", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));

        _class.AddMethod(ownMethod);
        _class.AddMethod(overridenMethod);

        // Act
        var methods = _class.GetPublicOrProtectedMethods();

        // Assert
        methods.Should().HaveCount(3);
        methods.Should().Contain(m => m.Name == "BaseMethod");
        methods.Should().Contain(m => m.Name == "BaseMethod2");
        methods.Should().Contain(m => m.Name == "TestMethod");
    }

    [TestMethod]
    public void GetPublicOrProtectedMethods_ShouldReturnOnlyPublicAndProtectedMethods()
    {
        // Arrange
        var publicMethod = new CompositeMethod("PublicMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));
        var protectedMethod = new CompositeMethod("ProtectedMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("protected"));
        var privateMethod = new CompositeMethod("PrivateMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("private"));

        _class.AddMethod(publicMethod);
        _class.AddMethod(protectedMethod);
        _class.AddMethod(privateMethod);

        // Act
        var methods = _class.GetPublicOrProtectedMethods();

        // Assert
        methods.Should().HaveCount(2);
        methods.Should().Contain(m => m.AccessType.Name.Equals("public"));
        methods.Should().Contain(m => m.AccessType.Name.Equals("protected"));
        methods.Should().NotContain(m => m.AccessType.Name.Equals("private"));
    }

    [TestMethod]
    public void GetPublicMethods_ShouldReturnOnlyPublicMethods()
    {
        // Arrange
        var publicMethod = new CompositeMethod("PublicMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("public"));
        var protectedMethod = new CompositeMethod("ProtectedMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("protected"));
        var privateMethod = new CompositeMethod("PrivateMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace),
            new Access("private"));

        _class.AddMethod(publicMethod);
        _class.AddMethod(protectedMethod);
        _class.AddMethod(privateMethod);

        // Act
        var methods = _class.GetPublicMethods();

        // Assert
        methods.Should().HaveCount(1);
        methods.Should().Contain(m => m.AccessType.Name.Equals("public"));
        methods.Should().NotContain(m => m.AccessType.Name.Equals("protected"));
        methods.Should().NotContain(m => m.AccessType.Name.Equals("private"));
    }

    [TestMethod]
    public void AddAttribute_WhenAttributeAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");
        var simulatedAttribute = new SimulatedAttribute("TestAttribute", false, accessType, simulatedType, simulatedType);
        _class.AddAttribute(simulatedAttribute);

        // Act
        var act = () => _class.AddAttribute(simulatedAttribute);

        // Assert
        act.Should().Throw<InvalidResourceException>()
            .WithMessage("Attribute with the same name already exists.");
    }

    [TestMethod]
    public void RemoveAttribute_ShouldRemoveAttribute()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");
        var simulatedAttribute = new SimulatedAttribute("TestAttribute", false, accessType, simulatedType, simulatedType);
        _class.AddAttribute(simulatedAttribute);

        // Act
        _class.RemoveAttribute(simulatedAttribute);

        // Assert
        _class.Attributes.Should().HaveCount(0);
    }

    [TestMethod]
    public void RemoveAttribute_WhenAttributeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");
        var simulatedAttribute = new SimulatedAttribute("TestAttribute", false, accessType, simulatedType, simulatedType);

        // Act
        Action act = () => _class.RemoveAttribute(simulatedAttribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Attribute not found.");
    }

    [TestMethod]
    public void AddSealedMethod_WhenMethodDoesNotOverrideBaseClassMethod_ShouldThrowException()
    {
        // Arrange
        var baseClass = new Class("BaseClass", false, false, null, _namespace);
        _class.BaseClass = baseClass;

        var method = new CompositeMethod("TestMethod", false, true, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));

        // Act
        var act = () => _class.AddMethod(method);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Method cannot be sealed because it is not an override.");
    }
    
    [TestMethod]
    public void AddOverrideMethod_WhenBaseClassMethodDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var baseClass = new Class("BaseClass", false, false, null, _namespace);
        _class.BaseClass = baseClass;

        var method = new CompositeMethod("TestMethod", false, false, false, false, true, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));

        // Act
        var act = () => _class.AddMethod(method);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot override a method that does not exist in the base class.");
    }
    
    [TestMethod]
    public void AddOverrideMethod_WhenBaseClassMethodIsNotVirtual_ShouldThrowException()
    {
        // Arrange
        var baseMethod = new CompositeMethod("TestMethod", false, false, false, false, false, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));

        var baseClass = new Class("BaseClass", false, false, null, _namespace);
        baseClass.AddMethod(baseMethod);
        _class.BaseClass = baseClass;

        var method = new CompositeMethod("TestMethod", false, false, false, false, true, new SimulatedType("SomeClass", _namespace),
            new SimulatedType("void", _namespace), new Access("public"));

        // Act
        var act = () => _class.AddMethod(method);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot override a method that is not virtual in the base class.");
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenAreTheSameClass_ShouldReturnTrue()
    {
        // Arrange
        var name = _class.Name;
        var testClass = new Class(name, false, false, null, _namespace);

        // Act
        var result = _class.CanBeInstantiatedBy(testClass);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenAreNotTheSame_AndBaseClassIsNull_ShouldReturnFalse()
    {
        // Arrange
        var testClass = new Class("OtherClass", false, false, null, _namespace);
        _class.BaseClass = null;

        // Act
        var result = _class.CanBeInstantiatedBy(testClass);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenClassIsMyBaseClass_ShouldReturnTrue()
    {
        // Arrange
        var testClass = new Class("OtherClass", false, false, null, _namespace);
        _class.BaseClass = testClass;

        // Act
        var result = _class.CanBeInstantiatedBy(testClass);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenClassIsInheritedByOtherClassInTheSameHierarchy_ShouldReturnTrue()
    {
        // Arrange
        var upperClass = new Class("UpperClass", false, false, null, _namespace);
        var testClass = new Class("OtherClass", false, false, upperClass, _namespace);
        var inheritedClass = new Class("InheritedClass", false, false, testClass, _namespace);
        _class.BaseClass = inheritedClass;
        // Act
        var result = _class.CanBeInstantiatedBy(upperClass);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void AddInterface_WhenInterfaceIsAlreadyImplemented_ShouldThrowException()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        _class.Interfaces.Add(@interface);

        // Act
        var act = () => _class.ImplementInterface(@interface, []);

        // Assert
        act.Should().Throw<InvalidResourceException>()
            .WithMessage($"Interface {@interface.Name} is already implemented.");
    }

    [TestMethod]
    public void AddInterface_WhenInterfaceIsNotImplemented_ShouldAddInterface()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);

        // Act
        var act = () => _class.ImplementInterface(@interface, []);

        // Assert
        act.Should().NotThrow();
        _class.Interfaces.Should().Contain(@interface);
    }

    [TestMethod]
    public void CanBeInstantiatedBy_Interface_WhenClassImplementsInterface_ShouldReturnTrue()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        _class.ImplementInterface(@interface, []);

        // Act
        var result = _class.CanBeInstantiatedBy(@interface);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_Interface_WhenClassDoesNotImplementInterface_AndBaseClassIsNull_ShouldReturnFalse()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        _class.BaseClass = null;

        // Act
        var result = _class.CanBeInstantiatedBy(@interface);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_Interface_WhenSomeBaseClassImplementsInterface_ShouldReturnTrue()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        var baseBaseClass = new Class("BaseBaseClass", false, false, null, _namespace);
        var baseClass = new Class("BaseClass", false, false, baseBaseClass, _namespace);
        baseBaseClass.ImplementInterface(@interface, []);
        _class.BaseClass = baseClass;

        // Act
        var result = _class.CanBeInstantiatedBy(@interface);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_Interface_WhenClassIsAbstract_ShouldThrowBusinessException()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        _class.IsAbstract = true;
        _class.Interfaces.Add(@interface);

        // Act
        var act = () => _class.CanBeInstantiatedBy(@interface);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("An abstract class cannot be instantiated.");
    }

    [TestMethod]
    public void CanBeInstantiatedBy_WhenReferenceTypeIsSimulatedType_ShouldReturnFalse()
    {
        // Arrange
        var referenceType = new SimulatedType("SimulatedType", _namespace);

        // Act
        var result = _class.CanBeInstantiatedBy(referenceType);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void CanBeInstantiatedBy_Class_WhenClassIsAbstract_ShouldThrowBusinessException()
    {
        // Arrange
        var testClass = new Class("TestClass", true, false, null, _namespace);
        _class.IsAbstract = true;

        // Act
        var act = () => _class.CanBeInstantiatedBy(testClass);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("An abstract class cannot be instantiated.");
    }

    [TestMethod]
    public void ImplementInterface_WhenRequiredMethodsAreNotImplementedOrProvided_ShouldThrowException()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        var interfaceMethod1 = new CompositeMethod("Method1", false, false, false, false, false, null,
            new SimulatedType("void", _namespace), new Access("public"));
        var interfaceMethod2 = new CompositeMethod("Method2", false, false, false, false, false, null,
            new SimulatedType("void", _namespace), new Access("public"));
        @interface.Methods.Add(interfaceMethod1);
        @interface.Methods.Add(interfaceMethod2);

        var methods = new List<Method>(); // No methods provided

        // Act
        var act = () => _class.ImplementInterface(@interface, methods);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"Interface {@interface.Name} requires methods to be implemented.");
    }

    [TestMethod]
    public void ImplementInterface_WhenRequiredMethodsAreImplementedOrProvided_ShouldAddMethodsAndInterface()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        var interfaceMethod1 = new CompositeMethod("Method1", false, false, false, false, false, null,
            new SimulatedType("void", _namespace), new Access("public"));
        var interfaceMethod2 = new CompositeMethod("Method2", false, false, false, false, false, null,
            new SimulatedType("void", _namespace), new Access("public"));
        @interface.Methods.Add(interfaceMethod1);
        @interface.Methods.Add(interfaceMethod2);

        var method1 = new CompositeMethod("Method1", false, false, false, false, false, null,
            new SimulatedType("void", _namespace), new Access("public"));
        var method2 = new CompositeMethod("Method2", false, false, false, false, false, null,
            new SimulatedType("void", _namespace), new Access("public"));
        _class.AddMethod(method1);

        var methods = new List<Method> { method1, method2 };

        // Act
        _class.ImplementInterface(@interface, methods);

        // Assert
        _class.Interfaces.Should().Contain(@interface);
        _class.Methods.Count.Should().Be(2);
        _class.Methods.Should().Contain(method1);
        _class.Methods.Should().Contain(method2);
    }

    [TestMethod]
    public void RemoveInterface_WhenInterfaceIsImplemented_ShouldRemoveInterface()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);
        _class.Interfaces.Add(@interface);

        // Act
        _class.RemoveInterface(@interface);

        // Assert
        _class.Interfaces.Should().NotContain(@interface);
    }

    [TestMethod]
    public void RemoveInterface_WhenInterfaceIsNotImplemented_ShouldThrowException()
    {
        // Arrange
        var @interface = new Interface("TestInterface", _namespace);

        // Act
        Action act = () => _class.RemoveInterface(@interface);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Interface {@interface.Name} not found.");
    }
}
