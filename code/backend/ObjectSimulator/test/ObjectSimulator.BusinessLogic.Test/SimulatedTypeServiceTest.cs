using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class SimulatedTypeServiceTest
{
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepositoryMock = null!;
    private Mock<IMethodRepository> _methodRepositoryMock = null!;
    private Mock<ITransformersRepository> _transformerRepositoryMock = null!;
    private Mock<IParameterInstanceValidator> _parameterInstanceValidatorMock = null!;
    private SimulatedTypeService _simulatedTypeService = null!;

    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _methodRepositoryMock = new Mock<IMethodRepository>(MockBehavior.Strict);
        _transformerRepositoryMock = new Mock<ITransformersRepository>(MockBehavior.Strict);
        _parameterInstanceValidatorMock = new Mock<IParameterInstanceValidator>(MockBehavior.Strict);
        _simulatedTypeService = new SimulatedTypeService(
            _simulatedTypeRepositoryMock.Object,
            _methodRepositoryMock.Object,
            _transformerRepositoryMock.Object, _parameterInstanceValidatorMock.Object);

        _testNamespace = new Namespace("TestNamespace");
    }

    [TestMethod]
    public void ExecuteMethod_When_ReferenceTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 999;
        var objectId = 1;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId, []);

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns((SimulatedType?)null).Verifiable();

        // Act
        var act = () => _simulatedTypeService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Reference type with ID {referenceId} not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenObjectTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 999;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId, []);

        var referenceType = new SimulatedType("ReferenceClass", _testNamespace);

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceType).Verifiable();
        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _simulatedTypeService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Object type with ID {objectId} not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenCannotInstantiateObjectFromThatReferenceType_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId, []);

        var referenceType = new Interface("ReferenceInterface", _testNamespace);
        var objectType = new Class("ObjectClass", false, false, null, _testNamespace);

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceType).Verifiable();
        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectType).Verifiable();

        // Act
        var act = () => _simulatedTypeService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"Cannot initialize an object of type {objectType.Name} from {referenceType.Name}.");
        _simulatedTypeRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenMethodDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 999;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId, []);

        var referenceClass = new Interface("ReferenceClass", _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, null, _testNamespace);
        objectClass.ImplementInterface(referenceClass, []);

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _simulatedTypeService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Method with ID {methodId} not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenMethodCannotBeCalledFromReferenceType_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId, []);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, referenceClass, _testNamespace);
        var method = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );
        objectClass.AddMethod(method);

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns(method).Verifiable();

        // Act
        var act = () => _simulatedTypeService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"This method is not accessible from {referenceClass.Name}.");
        _simulatedTypeRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenParameterInstanceTypeNotFound_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;
        
        var paramType = new SimulatedType("int", _testNamespace);
        var parameter = new Parameter("param1", paramType);
        var parameterInstance = new ParameterInstance(parameter.Name, paramType);
        var parameterInstanceArgs = new AddParameterInstanceArgs(parameterInstance.ParameterName, parameterInstance.InstanceType.Name);

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId, [parameterInstanceArgs]);

        var interfaceMethod = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: [parameter],
            localVariables: null,
            innerMethods: null
        );

        var referenceType = new Interface("TestReferenceClass", _testNamespace);
        referenceType.AddMethod(interfaceMethod);

        var objectType = new Class("ObjectClass", false, false, null, _testNamespace);
        var method = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: [parameter],
            localVariables: null,
            innerMethods: null
        );
        objectType.ImplementInterface(referenceType, [method]);
        
        var expectedResult = new ExecutedMethodResultDto($"{referenceType.Name}.{method.Name}({parameterInstance.ParameterName})");

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceType).Verifiable();

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectType).Verifiable();

        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns(method).Verifiable();
        
        _simulatedTypeRepositoryMock.Setup(st => st.GetByName(parameterInstance.InstanceType.Name))
            .Returns((SimulatedType?)null).Verifiable();

        // Act
        var act = () => _simulatedTypeService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type with name {parameterInstance.InstanceType.Name} not found.");
        _simulatedTypeRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenDataIsValid_ShouldReturnExecutedMethodResultDto()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;
        
        var paramType = new SimulatedType("int", _testNamespace);
        var parameter = new Parameter("param1", paramType);
        var parameterInstance = new ParameterInstance(parameter.Name, paramType);
        var parameterInstanceArgs = new AddParameterInstanceArgs(parameterInstance.ParameterName, parameterInstance.InstanceType.Name);

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId, [parameterInstanceArgs]);

        var interfaceMethod = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: [parameter],
            localVariables: null,
            innerMethods: null
        );

        var referenceType = new Interface("TestReferenceClass", _testNamespace);
        referenceType.AddMethod(interfaceMethod);

        var objectType = new Class("ObjectClass", false, false, null, _testNamespace);
        var method = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: [parameter],
            localVariables: null,
            innerMethods: null
        );
        objectType.ImplementInterface(referenceType, [method]);
        
        var stringTransformerMock = new Mock<AbstractTransformer>();
        var expectedResult = new ExecutedMethodResultDto($"{referenceType.Name}.{method.Name}({parameterInstance.ParameterName})");

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceType).Verifiable();

        _simulatedTypeRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectType).Verifiable();

        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns(method).Verifiable();

        stringTransformerMock.Setup(s => s.Transform(It.IsAny<string>()))
            .Returns(expectedResult);

        _transformerRepositoryMock.Setup(t => t.GetTransformerByName(null)).Returns(stringTransformerMock.Object);
        
        _simulatedTypeRepositoryMock.Setup(st => st.GetByName(parameterInstance.InstanceType.Name))
            .Returns(paramType).Verifiable();
        
        _parameterInstanceValidatorMock.Setup(v => v.Validate(method.Parameters, It.Is<List<ParameterInstance>>(l =>
            l.Count == 1 &&
            l[0].ParameterName == parameterInstance.ParameterName &&
            l[0].InstanceType == parameterInstance.InstanceType
        ))).Verifiable();

        // Act
        var result = _simulatedTypeService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ExecutedMethodResultDto>();
        result.ResultType.Should().Be(ExecuteMethodResultTypeDto.String);
        result.Result.Should().Be(expectedResult.Result);
        _simulatedTypeRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _transformerRepositoryMock.VerifyAll();
        stringTransformerMock.VerifyAll();
        _parameterInstanceValidatorMock.VerifyAll();
    }
}
