using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class MethodReachabilityValidatorTest
{
    private IMethodReachabilityValidator _validator = null!;
    private Mock<IAttributeRepository> _attributeRepository = null!;
    private Class _testClass = null!;
    private Method _testMethod = null!;
    private Method _testInnerMethod = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _attributeRepository = new Mock<IAttributeRepository>(MockBehavior.Strict);
        _validator = new MethodReachabilityValidator(_attributeRepository.Object);

        _testNamespace = new Namespace("TestNamespace");

        var objectClass = new Class("Object", false, false, null, _testNamespace);

        _testClass = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass,
            @namespace: _testNamespace
        );

        _testMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: _testClass,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        )
        { Id = 0 };

        _testClass.Methods.Add(_testMethod);

        _testInnerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        )
        { Id = 1 };
    }

    [TestMethod]
    public void IsReachable_WhenInnerMethodIsSameMethod_ReturnsTrue()
    {
        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, _testMethod);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsReachable_WhenInnerMethodBelongsToMethodClass_ReturnsTrue()
    {
        // Arrange
        _testClass.AddMethod(_testInnerMethod);

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, _testInnerMethod);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsReachable_WhenMethodBelongsToClassHierarchy_And_IsPublicOrProtected_ReturnsTrue()
    {
        // Arrange
        _testInnerMethod.AccessType = new Access("protected");
        _testClass.BaseClass!.AddMethod(_testInnerMethod);

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, _testInnerMethod);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsReachable_WhenInnerMethodIsFromClassAttribute_And_IsPublic_ReturnsTrue()
    {
        // Arrange
        var attributeClass = new Class(
            name: "AttributeClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        );

        attributeClass.AddMethod(_testInnerMethod);

        var attribute = new SimulatedAttribute(
            name: "Attribute1", isStatic: false,
            accessType: new Access("public"),
            referenceType: attributeClass,
            instanceType: attributeClass
        );

        _testClass.AddAttribute(attribute);

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, _testInnerMethod);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsReachable_WhenInnerMethodIsFromMethodParameter_And_IsPublic_ReturnsTrue()
    {
        // Arrange
        var parameterClass = new Class(
            name: "ParameterClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        );

        var parameter = new Parameter(
            name: "parameter1",
            simulatedType: parameterClass
        );

        parameterClass.AddMethod(_testInnerMethod);
        _testMethod.AddParameter(parameter);

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, _testInnerMethod);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsReachable_WhenInnerMethodIsFromMethodLocalVariable_And_IsPublic_ReturnsTrue()
    {
        // Arrange

        var localVariableClass = new Class(
            name: "LocalVariableClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        );

        var localVariable = new LocalVariable(
            name: "localVariable1",
            referenceType: localVariableClass,
            instanceType: localVariableClass
        );

        localVariableClass.AddMethod(_testInnerMethod);
        _testMethod.AddLocalVariable(localVariable);

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, _testInnerMethod);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void AddInnerMethodCall_WhenInnerMethodIsNotReachable_ReturnsFalse()
    {
        // Arrange
        var unreachableInnerMethod = new CompositeMethod(
            name: "UnreachableInnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        )
        { Id = 999 };

        _attributeRepository.Setup(repo => repo.GetAllPublicStaticAttributes())
            .Returns([]).Verifiable();

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, unreachableInnerMethod);

        // Assert
        result.Should().BeFalse();
        _attributeRepository.VerifyAll();
    }

    [TestMethod]
    public void IsReachable_WhenInnerMethodIsPublicAndStatic_ReturnsTrue()
    {
        // Arrange
        var anotherClass = new Class(
            name: "AnotherClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        );
        
        var staticInnerMethod = new CompositeMethod(
            name: "StaticInnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: true, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        )
        { Id = 2 };

        anotherClass.AddMethod(staticInnerMethod);

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, staticInnerMethod);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsReachable_WhenInnerMethodIsFromPublicStaticAttribute_And_IsPublic_ReturnsTrue()
    {
        // Arrange
        var staticAttributeClass = new Class(
            name: "StaticAttributeClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        );

        staticAttributeClass.AddMethod(_testInnerMethod);

        var staticAttribute = new SimulatedAttribute(
            name: "StaticAttribute1", isStatic: true,
            accessType: new Access("public"),
            referenceType: staticAttributeClass,
            instanceType: staticAttributeClass
        );
        
        staticAttributeClass.AddAttribute(staticAttribute);

        _attributeRepository.Setup(repo => repo.GetAllPublicStaticAttributes())
            .Returns([staticAttribute]);

        // Act
        var result = _validator.IsReachable(_testClass, _testMethod, _testInnerMethod);

        // Assert
        result.Should().BeTrue();
    }
}
