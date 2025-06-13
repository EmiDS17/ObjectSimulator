using FluentAssertions;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ParameterInstanceValidatorTest
{
    private IParameterInstanceValidator _parameterInstanceValidator = null!;
    private Namespace _testNamespace = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _parameterInstanceValidator = new ParameterInstanceValidator();
        
        _testNamespace = new Namespace("TestNamespace");
    }
    
    [TestMethod]
    public void Validate_WhenParameterInstanceListCountIsDifferentFromParameterListCount_ThrowsException()
    {
        // Arrange
        var parameters = new List<Parameter>
        {
            new("param1", new SimulatedType("int", _testNamespace)),
            new("param2", new SimulatedType("string", _testNamespace))
        };
        
        var parameterInstances = new List<ParameterInstance>
        {
            new("param1", new SimulatedType("int", _testNamespace))
        };
        
        // Act 
        var act = () => _parameterInstanceValidator.Validate(parameters, parameterInstances);
        
        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("The amount of parameter instances does not match the amount of parameters.");
    }
}
