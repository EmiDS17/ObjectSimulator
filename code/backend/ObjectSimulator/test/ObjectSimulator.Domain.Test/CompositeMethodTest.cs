using FluentAssertions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Test;

[TestClass]
public class CompositeMethodTest
{
    private CompositeMethod _compositeMethod = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _testNamespace = new Namespace("TestNamespace");
        var simulatedType = new SimulatedType("int", _testNamespace);
        var declaringType = new SimulatedType("Integer", _testNamespace);
        var accessType = new Access("public");

        _compositeMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: declaringType,
            returnSimulatedType: simulatedType,
            accessType: accessType,
            parameters: null,
            localVariables: null,
            innerMethods: null
        )
        { Id = 1 };
    }

    [TestMethod]
    public void AddInnerMethod_ShouldAddInnerMethod()
    {
        // Arrange
        var declaringType = new SimulatedType("String", _testNamespace);

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: declaringType,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("private"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        var source = "source";

        // Act
        _compositeMethod.AddInnerMethod(source, innerMethod, []);

        // Assert
        _compositeMethod.InnerMethods.Should().HaveCount(1);
        _compositeMethod.InnerMethods[0].Source.Should().Be(source);
        _compositeMethod.InnerMethods[0].InnerMethod.Should().Be(innerMethod);
        _compositeMethod.InnerMethods[0].ParameterInstances.Should().BeEmpty();
    }

    [TestMethod]
    public void AddParameter_ShouldAddParameter()
    {
        // Arrange
        var parameter = new Parameter("param1", new SimulatedType("int", _testNamespace));

        // Act
        _compositeMethod.AddParameter(parameter);

        // Assert
        _compositeMethod.Parameters.Should().HaveCount(1);
        var addedParameter = _compositeMethod.Parameters[0];
        addedParameter.Should().Be(parameter);
        addedParameter.ReferenceType.Should().Be(parameter.ReferenceType);
    }

    [TestMethod]
    public void AddLocalVariable_ShouldAddLocalVariable()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _testNamespace);
        var localVariable = new LocalVariable("var1", simulatedType, simulatedType);

        // Act
        _compositeMethod.AddLocalVariable(localVariable);

        // Assert
        _compositeMethod.LocalVariables.Should().HaveCount(1);
        var addedLocalVariable = _compositeMethod.LocalVariables[0];
        addedLocalVariable.Should().Be(localVariable);
        addedLocalVariable.ReferenceType.Should().Be(localVariable.ReferenceType);
    }

    [TestMethod]
    public void AddParameter_WhenParameterAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var parameter = new Parameter("param1", new SimulatedType("int", _testNamespace));
        _compositeMethod.Parameters.Add(parameter);

        // Act
        Action act = () => _compositeMethod.AddParameter(parameter);

        // Assert
        act.Should().Throw<InvalidResourceException>()
            .WithMessage("Parameter with same name already exists.");
    }

    [TestMethod]
    public void AddLocalVariable_WhenVariableAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var simulatedType = new SimulatedType("int", _testNamespace);
        var localVariable = new LocalVariable("var1", simulatedType, simulatedType);
        _compositeMethod.LocalVariables.Add(localVariable);

        // Act
        Action act = () => _compositeMethod.AddLocalVariable(localVariable);

        // Assert
        act.Should().Throw<InvalidResourceException>()
            .WithMessage("Local variable with same name already exists.");
    }

    [TestMethod]
    public void Execute_ShouldInitializeCallStack()
    {
        // Arrange

        // Act
        var act = () => _compositeMethod.Execute([]);

        // Assert
        act.Should().NotThrow<NullReferenceException>();
    }

    [TestMethod]
    public void Execute_WhenMethodIsInCallStack_ThrowsException()
    {
        // Arrange
        _compositeMethod.AddInnerMethod("this", _compositeMethod, []);

        // Act
        var act = () => _compositeMethod.Execute([]);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Uncontrolled recursion can cause infinite execution or a stack overflow.");
    }

    [TestMethod]
    public void Execute_ShouldReturnMethodNamePlusBraces()
    {
        // Arrange
        var expectedMethodName = _compositeMethod.Name + "()";

        // Act
        var result = _compositeMethod.Execute([]);

        // Assert
        result.Should().Be(expectedMethodName);
    }

    [TestMethod]
    public void Execute_WhenMethodHasParameters_ShouldIncludeTheirInstanceTypes()
    {
        // Arrange
        var baseType = new Class("BaseType", false,false, null, _testNamespace);
        var derivedType = new Class("DerivedType", false, false, baseType, _testNamespace);
        
        var interfaceType = new Interface("InterfaceType", _testNamespace);
        baseType.ImplementInterface(interfaceType, []);
        
        var parameter1 = new Parameter("param1", baseType);
        var parameter2 = new Parameter("param2", interfaceType);
        _compositeMethod.Parameters.Add(parameter1);
        _compositeMethod.Parameters.Add(parameter2);
        
        var paramInstance1 = new ParameterInstance(parameter1.Name, derivedType);
        var paramInstance2 = new ParameterInstance(parameter2.Name, baseType);
        var instances = new List<ParameterInstance> { paramInstance1, paramInstance2 };

        var expectedString =
            $"{_compositeMethod.Name}({paramInstance1.InstanceType.Name}, {paramInstance2.InstanceType.Name})";

        // Act
        var result = _compositeMethod.Execute(instances);

        // Assert
        result.Should().Be(expectedString);
    }

    [TestMethod]
    public void Execute_WhenMethodHasInnerMethods_ShouldIncludeThemWithIndentation()
    {
        // Arrange
        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: new SimulatedType("String", _testNamespace),
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("private"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        var parameter1 = new Parameter("param1", new SimulatedType("bool", _testNamespace));
        var parameter2 = new Parameter("param2", new SimulatedType("int", _testNamespace));
        
        var paramInstance1 = new ParameterInstance(parameter1.Name, parameter1.ReferenceType);
        var paramInstance2 = new ParameterInstance(parameter2.Name, parameter2.ReferenceType);
        var instances = new List<ParameterInstance> { paramInstance1, paramInstance2 };

        innerMethod.AddParameter(parameter1);
        innerMethod.AddParameter(parameter2);

        _compositeMethod.AddParameter(parameter1);

        _compositeMethod.AddInnerMethod("this", innerMethod, instances);
        _compositeMethod.AddInnerMethod("this", innerMethod, instances);

        var source1 = _compositeMethod.InnerMethods[0].Source;
        var source2 = _compositeMethod.InnerMethods[1].Source;

        var nl = Environment.NewLine;


        var expectedString = $"{_compositeMethod.Name}({paramInstance1.InstanceType.Name}){nl}" +
                             $"{new string(' ', 4)}{source1}.{innerMethod.Name}({paramInstance1.InstanceType.Name}, {paramInstance2.InstanceType.Name}){nl}" +
                             $"{new string(' ', 4)}{source2}.{innerMethod.Name}({paramInstance1.InstanceType.Name}, {paramInstance2.InstanceType.Name})";

        // Act
        var result = _compositeMethod.Execute(instances);

        // Assert
        result.Should().Be(expectedString);
        //ToDO: fix this test
    }

    [TestMethod]
    public void CompositeMethod_CannotBeAbstractAndSealed()
    {
        // Arrange
        Action act = () => _ = new CompositeMethod(
            name: "InvalidMethod",
            isAbstract: true,
            isSealed: true,
            isStatic: false,
            isVirtual: false,
            isOverride: false,
            declaringSimulatedType: new SimulatedType("TestType", _testNamespace),
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        // Act & Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A method cannot be both abstract and sealed.");
    }

    [TestMethod]
    public void CompositeMethod_CannotBeAbstractAndStatic()
    {
        // Arrange
        Action act = () => _ = new CompositeMethod(
            name: "InvalidMethod",
            isAbstract: true,
            isSealed: false,
            isStatic: true,
            isVirtual: false,
            isOverride: false,
            declaringSimulatedType: new SimulatedType("TestType", _testNamespace),
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        // Act & Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A method cannot be both abstract and static.");
    }

    [TestMethod]
    public void CompositeMethodCannotBeVirtualAndStatic()
    {
        // Arrange
        Action act = () => _ = new CompositeMethod(
            name: "InvalidMethod",
            isAbstract: false,
            isSealed: false,
            isStatic: true,
            isVirtual: true,
            isOverride: false,
            declaringSimulatedType: new SimulatedType("TestType", _testNamespace),
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        // Act & Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A method cannot be both virtual and static.");
    }

    [TestMethod]
    public void CompositeMethod_CannotBeOverrideAndStatic()
    {
        // Arrange
        Action act = () => _ = new CompositeMethod(
            name: "InvalidMethod",
            isAbstract: false,
            isSealed: false,
            isStatic: true,
            isVirtual: false,
            isOverride: true,
            declaringSimulatedType: new SimulatedType("TestType", _testNamespace),
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        // Act & Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A method cannot be both override and static.");
    }

    [TestMethod]
    public void CompositeMethod_CannotBeSealedAndVirtual()
    {
        // Arrange
        Action act = () => _ = new CompositeMethod(
            name: "InvalidMethod",
            isAbstract: false,
            isSealed: true,
            isStatic: false,
            isVirtual: true,
            isOverride: false,
            declaringSimulatedType: new SimulatedType("TestType", _testNamespace),
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        // Act & Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A method cannot be both sealed and virtual.");
    }
}
