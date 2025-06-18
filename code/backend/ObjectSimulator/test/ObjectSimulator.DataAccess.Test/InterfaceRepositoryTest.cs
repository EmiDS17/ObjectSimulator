using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.DataAccess.Test.Utility;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class InterfaceRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private IInterfaceRepository _interfaceRepository = null!;

    private Class _testClass = null!;
    private Interface _testInterface = null!;
    private Namespace _namespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _interfaceRepository = new InterfaceRepository(_context);
        _context.Database.EnsureCreated();

        _namespace = new Namespace("TestNamespace");

        _testClass = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        )
        { Id = 1 };

        _testInterface = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        )
        { Id = 2 };

        _testClass.Interfaces.Add(_testInterface);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Add_Interface_ShouldAddToDatabase()
    {
        // Arrange
        var interfaceToAdd = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );

        // Act
        _interfaceRepository.Add(interfaceToAdd);
        _context.SaveChanges();

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var types = otherContext.SimulatedTypes.OfType<Interface>().ToList();

        types.Should().HaveCount(1);

        var addedInterface = types.First();
        addedInterface.Should().NotBeNull();
        addedInterface.Id.Should().Be(interfaceToAdd.Id);
        addedInterface.Name.Should().Be("TestInterface");
    }

    [TestMethod]
    public void Delete_Interface_ShouldRemoveFromDatabase()
    {
        // Arrange
        var interfaceToDelete = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Add(interfaceToDelete);
        otherContext.SaveChanges();

        // Act
        _interfaceRepository.Delete(interfaceToDelete);
        _context.SaveChanges();

        // Assert
        using var anotherContext = DbContextBuilder.BuildTestDbContext();

        var types = anotherContext.SimulatedTypes.OfType<Interface>().ToList();

        types.Should().NotContain(interfaceToDelete);
    }

    [TestMethod]
    public void GetById_Interface_ShouldReturnCorrectInterface()
    {
        // Arrange
        var interfaceToGet = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Add(interfaceToGet);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.GetById(interfaceToGet.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(interfaceToGet.Id);
        result.Name.Should().Be(interfaceToGet.Name);
    }

    [TestMethod]
    public void GetByName_Interface_ShouldReturnCorrectInterface()
    {
        // Arrange
        var interfaceToGet = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Add(interfaceToGet);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.GetByName(interfaceToGet.Name);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(interfaceToGet.Id);
        result.Name.Should().Be(interfaceToGet.Name);
    }

    [TestMethod]
    public void IsBeingUsed_Interface_ShouldReturnFalseWhenNotUsed()
    {
        // Arrange
        var interfaceToCheck = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Add(interfaceToCheck);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.IsBeingUsed(interfaceToCheck.Id);

        // Assert
        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsBeingUsed_Interface_WhenInterfaceIsAttributeReferenceType_ShouldReturnTrue()
    {
        // Arrange
        var accessType = new Access(
            name: "public"
        );

        var attribute = new SimulatedAttribute(
            name: "TestAttribute", isStatic: false,
            accessType: accessType, referenceType: _testInterface, instanceType: _testClass);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.AddRange(accessType, _testInterface, _testClass, attribute);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.IsBeingUsed(_testInterface.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_Interface_WhenInterfaceIsParameterReferenceType_ShouldReturnTrue()
    {
        // Arrange
        var parameter = new Parameter(
            name: "TestParameter",
            referenceType: _testInterface
        );

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.AddRange(_testClass, _testInterface, parameter);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.IsBeingUsed(_testInterface.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_Interface_WhenInterfaceIsLocalVariableReferenceType_ShouldReturnTrue()
    {
        // Arrange
        var localVariable = new LocalVariable(
            name: "TestLocalVariable",
            referenceType: _testInterface,
            instanceType: _testClass
        );

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.AddRange(_testClass, _testInterface, localVariable);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.IsBeingUsed(_testInterface.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_Interface_WhenInterfaceIsMethodReturnType_ShouldReturnTrue()
    {
        // Arrange
        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: _testClass,
            returnSimulatedType: _testInterface,
            accessType: new Access(name: "public")
        );

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.AddRange(_testClass, _testInterface, method);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.IsBeingUsed(_testInterface.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void GetAll_ShouldReturnAllInterfaces()
    {
        // Arrange
        var interface1 = new Interface(name: "Interface1", @namespace: _namespace);
        var interface2 = new Interface(name: "Interface2", @namespace: _namespace);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.AddRange(interface1, interface2);
        otherContext.SaveChanges();

        // Act
        var result = _interfaceRepository.GetAll();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(i => i.Name == "Interface1");
        result.Should().Contain(i => i.Name == "Interface2");
    }
}
