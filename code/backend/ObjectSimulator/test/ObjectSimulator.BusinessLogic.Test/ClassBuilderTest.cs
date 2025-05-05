using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ClassBuilderTest
{
    private ClassBuilder _classBuilder = null!;
    private Class? _baseClass;
    private string _name = "";
    private bool _isAbstract;
    private bool _isSealed;
    
    [TestInitialize]
    public void Setup()
    {
        _classBuilder = new ClassBuilder();
         _baseClass = new Class("Object", false, false, null);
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
        _classBuilder.setInitialValues(name, isAbstract, isSealed, _baseClass);
        
        // Assert
        var simulatedClass = _classBuilder.getClass();
        simulatedClass.Name.Should().Be(name);
        simulatedClass.IsAbstract.Should().Be(isAbstract);
        simulatedClass.IsSealed.Should().Be(isSealed);
        simulatedClass.BaseClass.Should().Be(_baseClass);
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
        var result = () => _classBuilder.setInitialValues(name,isAbstract,isSealed,_baseClass);
        
        // Assert
        result.Should().Throw<ArgumentException>();
    }

    #endregion
    
    #region AddAttribute
    
    [TestMethod]
    
    public void AddAttribute_ShouldAddAttribute()
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var name = "TestAttribute";
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");
        
        // Act
        _classBuilder.addAttribute(name, simulatedType, accessType);
        
        // Assert
        var simulatedClass = _classBuilder.getClass();
        simulatedClass.Attributes.Should().HaveCount(1);
        simulatedClass.Attributes[0].Name.Should().Be(name);
        simulatedClass.Attributes[0].SimulatedType.Should().Be(simulatedType);
        simulatedClass.Attributes[0].AccessType.Should().Be(accessType);
    }
    
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    public void AddAttribute_ShouldThrowExceptionIfNameIsNullOrWhiteSpace(string name)
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");
        
        // Act
        var result = () => _classBuilder.addAttribute(name, simulatedType, accessType);
        
        // Assert
        result.Should().Throw<ArgumentException>();
    }
    
    
    [TestMethod]
    public void AddAttribute_ShouldThrowExceptionIfSimulatedTypeIsNull()
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var name = "TestAttribute";
        var accessType = new Access("public");
        
        // Act
        var result = () => _classBuilder.addAttribute(name, null, accessType);
        
        // Assert
        result.Should().Throw<ArgumentException>();
    }
    
    [TestMethod]
    
    public void AddAttribute_ShouldThrowExceptionIfAccessTypeIsNull() 
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var name = "TestAttribute";
        var simulatedType = new SimulatedType("int");
        
        // Act
        var result = () => _classBuilder.addAttribute(name, simulatedType, null);
        
        // Assert
        result.Should().Throw<ArgumentException>();
    }
    
    [TestMethod]
    
    public void AddAttribute_ShouldThrowExceptionIfClassNotInitialized()
    {
        // Arrange
        var name = "TestAttribute";
        var simulatedType = new SimulatedType("int");
        var accessType = new Access("public");
        
        // Act
        var result = () => _classBuilder.addAttribute(name, simulatedType, accessType);
        
        // Assert
        result.Should().Throw<NullReferenceException>().WithMessage("Class not initialized. Please call setInitialValues first.");
    }
    
    #endregion

    #region AddMethod
    
    [TestMethod]
    
    public void AddMethod_ShouldAddMethod()
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var name = "TestMethod";
        var isAbstract = false;
        var isSealed = false;
        var returnType = new SimulatedType("int");
        var accessType = new Access("public");
        var parameter = new Parameter("param1", returnType);
        var localVariable = new LocalVariable("var1", returnType);
        var innerMethod = new CompositeMethod(
            name: name,
            isAbstract: isAbstract,
            isSealed: isSealed,
            declaringSimulatedType: null,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: new List<Parameter> { parameter },
            localVariables: new List<LocalVariable> { localVariable },
            innerMethods: null
        );
        
        
        // Act
        _classBuilder.addMethod(name, isAbstract, isSealed, returnType, accessType, new List<Parameter> { parameter },
            new List<LocalVariable> { localVariable }, [new InnerMethodLink("test",innerMethod)]);
        
        // Assert
        var simulatedClass = _classBuilder.getClass();
        simulatedClass.Methods.Should().HaveCount(1);
        simulatedClass.Methods[0].Name.Should().Be(name);
        simulatedClass.Methods[0].IsAbstract.Should().Be(isAbstract);
        simulatedClass.Methods[0].IsSealed.Should().Be(isSealed);
        simulatedClass.Methods[0].ReturnType.Should().Be(returnType);
        simulatedClass.Methods[0].AccessType.Should().Be(accessType);
        simulatedClass.Methods[0].InnerMethods[0].InnerMethod.Should().Be(innerMethod);
    }
    
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    public void AddMethod_ShouldThrowExceptionIfNameIsNullOrWhiteSpace(string name)
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var isAbstract = false;
        var isSealed = false;
        var returnType = new SimulatedType("int");
        var accessType = new Access("public");
        var parameter = new Parameter("param1", returnType);
        var localVariable = new LocalVariable("var1", returnType);
        
        // Act
        var result = () => _classBuilder.addMethod(name, isAbstract, isSealed, returnType, accessType,
            new List<Parameter> { parameter }, new List<LocalVariable> { localVariable }, null);
        
        // Assert
        result.Should().Throw<ArgumentException>();
    }
    
    [TestMethod]
    public void AddMethod_ShouldThrowExceptionIfReturnTypeIsNull()
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var name = "TestMethod";
        var isAbstract = false;
        var isSealed = false;
        var accessType = new Access("public");
        var simulatedType = new SimulatedType("int");
        var parameter = new Parameter("param1", simulatedType);
        var localVariable = new LocalVariable("var1", simulatedType);

        // Act
        var result = () => _classBuilder.addMethod(name, isAbstract, isSealed, null, accessType,
            new List<Parameter> { parameter }, new List<LocalVariable> { localVariable }, null);
        
        // Assert
        result.Should().Throw<ArgumentException>();
    }

    
    [TestMethod]
    public void AddMethod_ShouldThrowExceptionIfAccessTypeIsNull()
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        var name = "TestMethod";
        var isAbstract = false;
        var isSealed = false;
        var returnType = new SimulatedType("int");
        var parameter = new Parameter("param1", returnType);
        var localVariable = new LocalVariable("var1", returnType);
        
        // Act
        var result = () => _classBuilder.addMethod(name, isAbstract, isSealed, returnType, null,
            new List<Parameter> { parameter }, new List<LocalVariable> { localVariable }, null);
        
        // Assert
        result.Should().Throw<ArgumentException>();
    }
    
    [TestMethod]
    public void AddMethod_ShouldThrowExceptionIfClassNotInitialized()
    {
        // Arrange
        var name = "TestMethod";
        var isAbstract = false;
        var isSealed = false;
        var returnType = new SimulatedType("int");
        var accessType = new Access("public");
        var parameter = new Parameter("param1", returnType);
        var localVariable = new LocalVariable("var1", returnType);
        
        // Act
        var result = () => _classBuilder.addMethod(name, isAbstract, isSealed, returnType, accessType,
            new List<Parameter> { parameter }, new List<LocalVariable> { localVariable }, null);
        
        // Assert
        result.Should().Throw<NullReferenceException>().WithMessage("Class not initialized. Please call setInitialValues first.");
    }
    #endregion
    
    #region getClass
    
    
    [TestMethod] 
    public void GetClass_ShouldReturnClass()
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        
        // Act
        var simulatedClass = _classBuilder.getClass();
        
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
        var result = () => _classBuilder.getClass();
        
        // Assert
        result.Should().Throw<NullReferenceException>().WithMessage("Class not initialized. Please call setInitialValues first.");
    }
    
    
    
    #endregion
    
    #region Reset
    [TestMethod]
    public void Reset_ShouldResetClassBuilder()
    {
        // Arrange
        _classBuilder.setInitialValues(_name, _isAbstract, _isSealed, _baseClass);
        
        // Act
        _classBuilder.reset();
        
        // Assert
        var result = ()=> _classBuilder.getClass();
        result.Should().Throw<NullReferenceException>().WithMessage("Class not initialized. Please call setInitialValues first.");
    }   
    
    #endregion
}
