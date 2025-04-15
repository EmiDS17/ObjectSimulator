using FluentAssertions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ClassBuilderTest
{
    private ClassBuilder _classBuilder = null!;
    private Class? _baseClass;
    
    [TestInitialize]
    
    public void setup()
    {
        _classBuilder = new ClassBuilder();
         _baseClass = new Class("Object", false, false, null);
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
        result.Should().Throw<Exception>();
    }

    #endregion
}
