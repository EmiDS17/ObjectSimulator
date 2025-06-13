using FluentAssertions;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ClassBuilderTest
{
    private IClassBuilder _classBuilder = null!;
    private Class _baseClass = null!;
    private string _name = "";
    private bool _isAbstract;
    private bool _isSealed;
    private Namespace _namespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _namespace = new Namespace("TestNamespace");
        _classBuilder = new ClassBuilder();
        _baseClass = new Class("Object", false, false, null, _namespace);
        _name = "TestClass";
        _isAbstract = false;
        _isSealed = false;
    }

    #region SetInitialValues

    [TestMethod]
    public void SetInitialValues_ShouldSetClassProperties()
    {
        // Arrange
        var name = "TestClass";
        var isAbstract = false;
        var isSealed = false;


        // Act
        _classBuilder.SetInitialValues(name, isAbstract, isSealed, _baseClass, _namespace);

        // Assert
        var simulatedClass = _classBuilder.GetClass();
        simulatedClass.Name.Should().Be(name);
        simulatedClass.IsAbstract.Should().Be(isAbstract);
        simulatedClass.IsSealed.Should().Be(isSealed);
        simulatedClass.BaseClass.Should().Be(_baseClass);
        simulatedClass.Namespace.Should().Be(_namespace);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    public void SetInitialValues_ShouldThrowExceptionIfNameIsNullOrWhiteSpace(string name)
    {
        // Arrange
        var isAbstract = false;
        var isSealed = false;

        // Act
        var result = () => _classBuilder.SetInitialValues(name, isAbstract, isSealed, _baseClass, _namespace);

        // Assert
        result.Should().Throw<ArgumentException>();
    }

    #endregion

    #region AddAttribute

    [TestMethod]
    public void AddAttribute_ShouldAddAttribute()
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);
        var name = "TestAttribute";
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");

        // Act
        _classBuilder.AddAttribute(name, false, simulatedType, simulatedType, accessType);

        // Assert
        var simulatedClass = _classBuilder.GetClass();
        simulatedClass.Attributes.Should().HaveCount(1);
        simulatedClass.Attributes[0].Name.Should().Be(name);
        simulatedClass.Attributes[0].IsStatic.Should().BeFalse();
        simulatedClass.Attributes[0].ReferenceType.Should().Be(simulatedType);
        simulatedClass.Attributes[0].AccessType.Should().Be(accessType);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    public void AddAttribute_ShouldThrowExceptionIfNameIsNullOrWhiteSpace(string name)
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");

        // Act
        var result = () => _classBuilder.AddAttribute(name, false, simulatedType, simulatedType, accessType);

        // Assert
        result.Should().Throw<BusinessException>();
    }


    [TestMethod]
    public void AddAttribute_ShouldThrowExceptionIfSimulatedTypeIsNull()
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);
        var name = "TestAttribute";
        var accessType = new Access("public");
        var instanceType = new SimulatedType("int", _namespace);

        // Act
        var result = () => _classBuilder.AddAttribute(name, false, null, instanceType, accessType);

        // Assert
        result.Should().Throw<ResourceNotFoundException>();
    }

    [TestMethod]
    public void AddAttribute_ShouldThrowExceptionIfInstanceTypeIsNull()
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);
        var name = "TestAttribute";
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");

        // Act
        var result = () => _classBuilder.AddAttribute(name, false, simulatedType, null, accessType);

        // Assert
        result.Should().Throw<ResourceNotFoundException>();
    }

    [TestMethod]
    public void AddAttribute_ShouldThrowExceptionIfAccessTypeIsNull()
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);
        var name = "TestAttribute";
        var simulatedType = new SimulatedType("int", _namespace);

        // Act
        var result = () => _classBuilder.AddAttribute(name, false, simulatedType, simulatedType, null);

        // Assert
        result.Should().Throw<ResourceNotFoundException>();
    }

    [TestMethod]
    public void AddAttribute_ShouldThrowExceptionIfClassNotInitialized()
    {
        // Arrange
        var name = "TestAttribute";
        var simulatedType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");

        // Act
        var result = () => _classBuilder.AddAttribute(name, false, simulatedType, simulatedType, accessType);

        // Assert
        result.Should().Throw<NullReferenceException>()
            .WithMessage("Class not initialized. Please call setInitialValues first.");
    }

    #endregion

    #region AddMethod

    [TestMethod]
    public void AddMethod_ShouldAddMethod()
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);
        var name = "TestMethod";
        var isAbstract = false;
        var isSealed = false;
        var isStatic = false;
        var isVirtual = false;
        var isOverride = false;
        var returnType = new SimulatedType("int", _namespace);
        var accessType = new Access("public");
        var parameter = new Parameter("param1", returnType);
        var parameterInstance = new ParameterInstance("param1", returnType);
        var localVariable = new LocalVariable("var1", returnType, returnType);
        var innerMethod = new CompositeMethod(
            name: name,
            isAbstract: isAbstract,
            isSealed: isSealed, isStatic: isStatic, isVirtual: isVirtual, isOverride: isOverride,
            declaringSimulatedType: null,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: [parameter],
            localVariables: [localVariable],
            innerMethods: null
        );

        var innerMethodLink = new InnerMethodLink("test", innerMethod, [parameterInstance]);

        var methodToAdd = new CompositeMethod(
            name: name,
            isAbstract: isAbstract,
            isSealed: isSealed, isStatic: isStatic, isVirtual: isVirtual, isOverride: isOverride,
            declaringSimulatedType: null,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: [parameter],
            localVariables: [localVariable],
            innerMethods: [innerMethodLink]
        );


        // Act
        _classBuilder.AddMethod(methodToAdd);

        // Assert
        var simulatedClass = _classBuilder.GetClass();
        simulatedClass.Methods.Should().HaveCount(1);
        simulatedClass.Methods[0].Name.Should().Be(name);
        simulatedClass.Methods[0].IsAbstract.Should().Be(isAbstract);
        simulatedClass.Methods[0].IsSealed.Should().Be(isSealed);
        simulatedClass.Methods[0].IsStatic.Should().Be(isStatic);
        simulatedClass.Methods[0].IsVirtual.Should().Be(isVirtual);
        simulatedClass.Methods[0].IsOverride.Should().Be(isOverride);
        simulatedClass.Methods[0].ReturnType.Should().Be(returnType);
        simulatedClass.Methods[0].AccessType.Should().Be(accessType);
        simulatedClass.Methods[0].InnerMethods[0].InnerMethod.Should().Be(innerMethod);
    }

    [TestMethod]
    public void AddMethod_WhenClassNotInitialized_ShouldThrowException()
    {
        // Arrange
        var methodToAdd = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("int", _namespace),
            accessType: new Access("public"),
            parameters: [],
            localVariables: [],
            innerMethods: []
        );

        // Act
        var result = () => _classBuilder.AddMethod(methodToAdd);

        // Assert
        result.Should().Throw<NullReferenceException>()
            .WithMessage("Class not initialized. Please call setInitialValues first.");
    }

    #endregion

    #region getClass

    [TestMethod]
    public void GetClass_ShouldReturnClass()
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);

        // Act
        var simulatedClass = _classBuilder.GetClass();

        // Assert
        simulatedClass.Should().NotBeNull();
        simulatedClass.Name.Should().Be(_name);
        simulatedClass.IsAbstract.Should().Be(_isAbstract);
        simulatedClass.IsSealed.Should().Be(_isSealed);
    }

    [TestMethod]
    public void GetClass_ShouldThrowExceptionIfClassNotInitialized()
    {
        // Arrange
        // No initialization

        // Act
        var result = _classBuilder.GetClass;

        // Assert
        result.Should().Throw<NullReferenceException>()
            .WithMessage("Class not initialized. Please call setInitialValues first.");
    }

    #endregion

    #region Reset

    [TestMethod]
    public void Reset_ShouldResetClassBuilder()
    {
        // Arrange
        _classBuilder.SetInitialValues(_name, _isAbstract, _isSealed, _baseClass, _namespace);

        // Act
        _classBuilder.Reset();

        // Assert
        var result = _classBuilder.GetClass;
        result.Should().Throw<NullReferenceException>()
            .WithMessage("Class not initialized. Please call setInitialValues first.");
    }

    #endregion
}
