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

    [TestMethod]
    public void Validate_WhenParameterInstancesHasAMissingParameter_ThrowsException()
    {
        // Arrange
        var param1 = new Parameter("param1", new SimulatedType("int", _testNamespace));
        var param2 = new Parameter("param2", new SimulatedType("string", _testNamespace));
        var parameters = new List<Parameter> { param1, param2 };

        var parameterInstances = new List<ParameterInstance>
        {
            new("param1", new SimulatedType("int", _testNamespace)),
            new("param777", new SimulatedType("string", _testNamespace))
        };

        // Act 
        var act = () => _parameterInstanceValidator.Validate(parameters, parameterInstances);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"Missing instance for parameter '{param2.Name}'.");
    }

    [TestMethod]
    public void Validate_WhenParameterInstanceCannotBeInstantiatedByParameter_ThrowsException()
    {
        // Arrange
        var param1 = new Parameter("param1", new SimulatedType("int", _testNamespace));
        var param2 = new Parameter("param2", new SimulatedType("string", _testNamespace));
        var parameters = new List<Parameter> { param1, param2 };

        var paramInstance1 = new ParameterInstance("param1", new SimulatedType("string", _testNamespace));
        var paramInstance2 = new ParameterInstance("param2", new SimulatedType("string", _testNamespace));
        var parameterInstances = new List<ParameterInstance> { paramInstance1, paramInstance2 };

        // Act 
        var act = () => _parameterInstanceValidator.Validate(parameters, parameterInstances);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"Parameter '{param1.Name}' expects type '{param1.ReferenceType.Name}', " +
                         $"but got '{paramInstance1.InstanceType.Name}'.");
    }

    [TestMethod]
    public void Validate_WhenParameterInstancesAreValid_DoesNotThrowException()
    {
        // Arrange
        var param1 = new Parameter("param1", new SimulatedType("int", _testNamespace));
        var param2 = new Parameter("param2", new SimulatedType("string", _testNamespace));
        var parameters = new List<Parameter> { param1, param2 };

        var paramInstance1 = new ParameterInstance("param1", new SimulatedType("int", _testNamespace));
        var paramInstance2 = new ParameterInstance("param2", new SimulatedType("string", _testNamespace));
        var parameterInstances = new List<ParameterInstance> { paramInstance1, paramInstance2 };

        // Act 
        Action act = () => _parameterInstanceValidator.Validate(parameters, parameterInstances);

        // Assert
        act.Should().NotThrow();
    }
}
