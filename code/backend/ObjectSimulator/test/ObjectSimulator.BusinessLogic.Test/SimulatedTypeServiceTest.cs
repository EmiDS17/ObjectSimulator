using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class SimulatedTypeServiceTest
{
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepository = null!;
    private Mock<IMethodRepository> _methodRepository = null!;
    private Mock<ITransformersRepository> _transformerRepository = null!;
    private SimulatedTypeService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeRepository = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _methodRepository = new Mock<IMethodRepository>(MockBehavior.Strict);
        _transformerRepository = new Mock<ITransformersRepository>(MockBehavior.Strict);
        _service = new SimulatedTypeService(
            _simulatedTypeRepository.Object,
            _methodRepository.Object,
            _transformerRepository.Object);
    }
    
    [TestMethod]
    public void ExecuteMethod_When_ReferenceTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 999;
        var objectId = 1;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Reference type with ID {referenceId} not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenObjectTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 999;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Object type with ID {objectId} not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenCannotInstantiateObjectFromThatReferenceType_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, null, _testNamespace);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"Cannot initialize an object of type {objectClass.Name} from {referenceClass.Name}.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenMethodDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 999;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, referenceClass, _testNamespace);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Method with ID {methodId} not found.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenMethodCannotBeCalledFromReferenceType_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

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

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns(method).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"This method is not accessible from {referenceClass.Name}.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenDataIsValid_ShouldReturnExecutedMethodResultDto()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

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
        referenceClass.AddMethod(method);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns(method).Verifiable();
        var stringTransformerMock = new Mock<AbstractTransformer>();
        stringTransformerMock.Setup(s => s.Transform(It.IsAny<string>()))
            .Returns(new ExecutedMethodResultDto("ReferenceClass.Method()"));
        _transformersRepositoryMock.Setup(t => t.GetTransformerByName(null)).Returns(stringTransformerMock.Object);

        var referenceCall = referenceClass.Name + ".";
        var expectedString = $"{referenceCall}{method.Execute()}";

        // Act
        var result = _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ExecutedMethodResultDto>();
        result.ResultType.Should().Be(ExecuteMethodResultTypeDto.String);
        result.Result.Should().Be(expectedString);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _transformersRepositoryMock.VerifyAll();
        stringTransformerMock.VerifyAll();
    }
}
