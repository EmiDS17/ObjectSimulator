using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class InterfaceServiceTest
{
    private Mock<IInterfaceRepository> _interfaceRepository = null!;
    private Mock<IAccessTypeRepository> _accessTypeRepository = null!;
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepository = null!;
    private Mock<INamespaceRepository> _namespaceRepository = null!;
    private IInterfaceService _interfaceService = null!;

    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _interfaceRepository = new Mock<IInterfaceRepository>(MockBehavior.Strict);
        _accessTypeRepository = new Mock<IAccessTypeRepository>(MockBehavior.Strict);
        _simulatedTypeRepository = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _namespaceRepository = new Mock<INamespaceRepository>(MockBehavior.Strict);

        _interfaceService = new InterfaceService(
            _interfaceRepository.Object,
            _accessTypeRepository.Object,
            _simulatedTypeRepository.Object,
            _namespaceRepository.Object
        );

        _testNamespace = new Namespace("TestNamespace");
    }

    [TestMethod]
    public void AddInterface_WhenInterfaceWithSameNameExists_ShouldThrowException()
    {
        // Arrange
        var parameterArgs = new AddParameterArgs("param1", "int");
        var methodArgs = new AddInterfaceMethodArgs("Method1", "void", [parameterArgs]);
        var args = new AddInterfaceArgs(null, "TestInterface", _testNamespace.Name, [methodArgs]);
        var existingInterface = new Interface("TestInterface", _testNamespace);
        _interfaceRepository.Setup(x => x.GetByName(args.Name))
            .Returns(existingInterface);

        // Act
        var act = () => _interfaceService.AddInterface(args);

        // Assert
        act.Should().Throw<InvalidResourceException>()
            .WithMessage($"An interface with the name '{args.Name}' already exists.");
        _interfaceRepository.VerifyAll();
    }

    [TestMethod]
    public void AddInterface_WhenNamespaceDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var parameterArgs = new AddParameterArgs("param1", "int");
        var methodArgs = new AddInterfaceMethodArgs("Method1", "void", [parameterArgs]);
        var namespaceName = "NonExistentNamespace";
        var args = new AddInterfaceArgs(null, "TestInterface", namespaceName, [methodArgs]);

        _interfaceRepository.Setup(x => x.GetByName(args.Name))
            .Returns((Interface?)null);

        _namespaceRepository.Setup(x => x.GetByName(namespaceName)).Returns((Namespace?)null)
            .Verifiable();

        // Act
        var act = () => _interfaceService.AddInterface(args);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Namespace '{args.NamespaceName}' not found.");
        _namespaceRepository.VerifyAll();
        _interfaceRepository.VerifyAll();
    }

    [TestMethod]
    public void AddInterface_WhenPublicAccessTypeNotFound_ShouldThrowException()
    {
        // Arrange
        var parameterArgs = new AddParameterArgs("param1", "int");
        var methodArgs = new AddInterfaceMethodArgs("Method1", "void", [parameterArgs]);
        var args = new AddInterfaceArgs(null, "TestInterface", _testNamespace.Name, [methodArgs]);

        _interfaceRepository.Setup(x => x.GetByName(args.Name))
            .Returns((Interface?)null);

        _namespaceRepository.Setup(x => x.GetByName(args.NamespaceName))
            .Returns(_testNamespace).Verifiable();

        _accessTypeRepository.Setup(x => x.GetAccessById(Access.PublicAccessId))
            .Returns((Access?)null);

        // Act
        var act = () => _interfaceService.AddInterface(args);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage("Access type 'public' not found.");
        _interfaceRepository.VerifyAll();
        _accessTypeRepository.VerifyAll();
        _namespaceRepository.VerifyAll();
    }

    [TestMethod]
    public void AddInterface_WhenMethodReturnTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var parameterArgs = new AddParameterArgs("param1", "int");
        var methodArgs = new AddInterfaceMethodArgs("Method1", "NonExistentType", [parameterArgs]);
        var args = new AddInterfaceArgs(null, "TestInterface", _testNamespace.Name, [methodArgs]);

        _interfaceRepository.Setup(x => x.GetByName(args.Name))
            .Returns((Interface?)null);

        _namespaceRepository.Setup(x => x.GetByName(args.NamespaceName))
            .Returns(_testNamespace).Verifiable();

        _accessTypeRepository.Setup(x => x.GetAccessById(Access.PublicAccessId))
            .Returns(new Access("public") { Id = Access.PublicAccessId });

        _simulatedTypeRepository.Setup(x => x.GetByName(methodArgs.ReturnTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _interfaceService.AddInterface(args);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{methodArgs.ReturnTypeName}' not found.");
        _accessTypeRepository.VerifyAll();
        _simulatedTypeRepository.VerifyAll();
        _namespaceRepository.VerifyAll();
    }

    [TestMethod]
    public void AddInterface_WhenParameterTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");
        var parameterArgs = new AddParameterArgs("param1", "NonExistentType");
        var methodArgs = new AddInterfaceMethodArgs("Method1", "void", [parameterArgs]);
        var args = new AddInterfaceArgs(null, "TestInterface", _testNamespace.Name, [methodArgs]);

        _interfaceRepository.Setup(x => x.GetByName(args.Name))
            .Returns((Interface?)null);

        _namespaceRepository.Setup(x => x.GetByName(args.NamespaceName))
            .Returns(_testNamespace).Verifiable();

        _accessTypeRepository.Setup(x => x.GetAccessById(Access.PublicAccessId))
            .Returns(new Access("public") { Id = Access.PublicAccessId });

        _simulatedTypeRepository.Setup(x => x.GetByName(methodArgs.ReturnTypeName))
            .Returns(new SimulatedType(methodArgs.ReturnTypeName, @namespace));

        _simulatedTypeRepository.Setup(x => x.GetByName(parameterArgs.ReferenceTypeName))
            .Returns((SimulatedType?)null);

        // Act
        var act = () => _interfaceService.AddInterface(args);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Type '{parameterArgs.ReferenceTypeName}' not found.");
        _interfaceRepository.VerifyAll();
        _accessTypeRepository.VerifyAll();
        _simulatedTypeRepository.VerifyAll();
        _namespaceRepository.VerifyAll();
    }

    [TestMethod]
    public void AddInterface_WhenAllConditionsMet_ShouldAddInterface()
    {
        // Arrange
        var parameterArgs = new AddParameterArgs("param1", "int");
        var methodArgs = new AddInterfaceMethodArgs("Method1", "void", [parameterArgs]);
        var args = new AddInterfaceArgs(null, "TestInterface", _testNamespace.Name, [methodArgs]);

        _interfaceRepository.Setup(x => x.GetByName(args.Name))
            .Returns((Interface?)null);

        _namespaceRepository.Setup(x => x.GetByName(args.NamespaceName))
            .Returns(_testNamespace);

        _accessTypeRepository.Setup(x => x.GetAccessById(Access.PublicAccessId))
            .Returns(new Access("public") { Id = Access.PublicAccessId });

        _simulatedTypeRepository.Setup(x => x.GetByName(methodArgs.ReturnTypeName))
            .Returns(new SimulatedType(methodArgs.ReturnTypeName, _testNamespace));

        _simulatedTypeRepository.Setup(x => x.GetByName(parameterArgs.ReferenceTypeName))
            .Returns(new SimulatedType(parameterArgs.ReferenceTypeName, _testNamespace));

        _interfaceRepository
            .Setup(x => x.Add(It.Is<Interface>(i => MatchesExpectedInterface(i, args, methodArgs, parameterArgs))))
            .Verifiable();

        // Act
        var act = () => _interfaceService.AddInterface(args);

        // Assert
        act.Should().NotThrow();
        _testNamespace.SimulatedTypes[0].Name.Should().Be(args.Name);
        _interfaceRepository.VerifyAll();
        _accessTypeRepository.VerifyAll();
        _simulatedTypeRepository.VerifyAll();
        _namespaceRepository.VerifyAll();
    }

    private static bool MatchesExpectedInterface(Interface i, AddInterfaceArgs args, AddInterfaceMethodArgs methodArgs,
        AddParameterArgs parameterArgs)
    {
        return i.Name == args.Name &&
               i.Methods.Count == 1 &&
               i.Methods[0].Name == methodArgs.MethodName &&
               i.Methods[0].ReturnType.Name ==
               methodArgs.ReturnTypeName &&
               i.Methods[0].Parameters.Count == 1 &&
               i.Methods[0].Parameters[0].Name ==
               parameterArgs.ParameterName &&
               i.Methods[0].Parameters[0].ReferenceType.Name ==
               parameterArgs.ReferenceTypeName &&
               i.Namespace.Name == args.NamespaceName;
    }

    [TestMethod]
    public void RemoveInterface_WhenInterfaceDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var interfaceId = 9999;
        _interfaceRepository.Setup(x => x.GetById(interfaceId))
            .Returns((Interface?)null);

        // Act
        var act = () => _interfaceService.RemoveInterface(interfaceId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Interface with ID '{interfaceId}' not found.");
        _interfaceRepository.VerifyAll();
    }

    [TestMethod]
    public void RemoveInterface_WhenInterfaceExists_ShouldRemoveInterface()
    {
        // Arrange
        var interfaceId = 1;
        var interfaceToRemove = new Interface("TestInterface", _testNamespace);
        _interfaceRepository.Setup(x => x.GetById(interfaceId))
            .Returns(interfaceToRemove);

        _interfaceRepository.Setup(x => x.IsBeingUsed(interfaceId)).Returns(false)
            .Verifiable();

        _interfaceRepository.Setup(x => x.Delete(interfaceToRemove))
            .Verifiable();

        // Act
        var act = () => _interfaceService.RemoveInterface(interfaceId);

        // Assert
        act.Should().NotThrow();
        _interfaceRepository.VerifyAll();
    }

    [TestMethod]
    public void RemoveInterface_WhenInterfaceIsBeingUsed_ShouldThrowException()
    {
        // Arrange
        var interfaceId = 1;
        var interfaceToRemove = new Interface("TestInterface", _testNamespace);
        _interfaceRepository.Setup(x => x.GetById(interfaceId))
            .Returns(interfaceToRemove);

        _interfaceRepository.Setup(x => x.IsBeingUsed(interfaceId))
            .Returns(true);

        // Act
        var act = () => _interfaceService.RemoveInterface(interfaceId);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"Cannot remove interface '{interfaceToRemove.Name}' because it is being used.");
        _interfaceRepository.VerifyAll();
    }

    [TestMethod]
    public void GetAllInterfaces_ShouldReturnAllInterfaces()
    {
        // Arrange
        var interfaceMethodParameterArgs = new AddParameterArgs("param1", "int");
        var interfaceMethodArgs = new AddInterfaceMethodArgs("Method1", "void", [interfaceMethodParameterArgs]);

        var interfaceParameter = new Parameter(
            interfaceMethodParameterArgs.ParameterName,
            new SimulatedType(interfaceMethodParameterArgs.ReferenceTypeName, _testNamespace)
        );

        var interfaceMethod = new CompositeMethod(interfaceMethodArgs.MethodName, false, false, false, false, false,
            null, new SimulatedType("void", _testNamespace), new Access("public"), [interfaceParameter]);

        var interface1 = new Interface("Interface1", _testNamespace) { Id = 1 };
        var interface2 = new Interface("Interface2", _testNamespace) { Id = 2 };
        interface1.AddMethod(interfaceMethod);

        _interfaceRepository.Setup(x => x.GetAll())
            .Returns([interface1, interface2]);

        // Act
        var result = _interfaceService.GetAllInterfaces();

        // Assert
        result.Interfaces.Should().HaveCount(2);
        var firstInterface = result.Interfaces[0];
        firstInterface.Id.Should().Be(1);
        firstInterface.Name.Should().Be("Interface1");
        firstInterface.NamespaceName.Should().Be(_testNamespace.Name);
        firstInterface.Methods.Should().HaveCount(1);
        firstInterface.Methods[0].MethodName.Should().Be("Method1");
        firstInterface.Methods[0].ReturnTypeName.Should().Be("void");
        firstInterface.Methods[0].Parameters.Should().HaveCount(1);
        firstInterface.Methods[0].Parameters[0].ParameterName.Should().Be("param1");
        firstInterface.Methods[0].Parameters[0].ReferenceTypeName.Should().Be("int");

        var secondInterface = result.Interfaces[1];
        secondInterface.Id.Should().Be(2);
        secondInterface.Name.Should().Be("Interface2");
        secondInterface.NamespaceName.Should().Be(_testNamespace.Name);
        secondInterface.Methods.Should().BeEmpty();
        _interfaceRepository.VerifyAll();
    }
}
