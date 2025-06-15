using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.DataAccess.Test.Utility;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class SimulatedTypeRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private ISimulatedTypeRepository _simulatedTypeRepository = null!;

    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _simulatedTypeRepository = new SimulatedTypeRepository(_context);
        _context.Database.EnsureCreated();

        _testNamespace = new Namespace("TestNamespace");
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void Add_SimulatedType_ShouldAddToDatabase()
    {
        // Arrange
        var simulatedType = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        );

        // Act
        _simulatedTypeRepository.Add(simulatedType);
        _context.SaveChanges();

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var types = otherContext.SimulatedTypes
            .Include(c => c.Methods)
            .Include(@class => ((Class)@class).BaseClass)
            .Include(@class => ((Class)@class).Attributes)
            .ToList();

        types.Should().HaveCount(1);

        var type = (Class)types.First();
        type.Should().NotBeNull();
        type.Id.Should().Be(simulatedType.Id);
        type.Name.Should().Be("TestClass");
        type.IsAbstract.Should().BeFalse();
        type.IsSealed.Should().BeFalse();
        type.BaseClass.Should().BeNull();
        type.Attributes.Should().BeEmpty();
        type.Methods.Should().BeEmpty();
    }

    [TestMethod]
    public void GetByName_WhenTypeExists_ShouldReturnSimulatedType()
    {
        // Arrange
        var typeName = "TestClass";
        var simulatedType = new Class(
            name: typeName,
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        );

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(simulatedType);
        otherContext.SaveChanges();

        // Act
        var result = _simulatedTypeRepository.GetByName(typeName) as Class;

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(typeName);
        result.Id.Should().Be(simulatedType.Id);
        result.Methods.Should().BeEmpty();
        result.Attributes.Should().BeEmpty();
        result.IsAbstract.Should().BeFalse();
        result.IsSealed.Should().BeFalse();
        result.BaseClass.Should().BeNull();
    }

    [TestMethod]
    public void GetById_WhenTypeExists_ShouldReturnSimulatedType()
    {
        // Arrange
        var typeId = 1;
        var simulatedType = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _testNamespace
        )
        { Id = typeId };

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(simulatedType);
        otherContext.SaveChanges();

        // Act
        var result = _simulatedTypeRepository.GetById(typeId) as Class;

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(simulatedType.Name);
        result.Id.Should().Be(simulatedType.Id);
        result.Methods.Should().BeEmpty();
        result.Attributes.Should().BeEmpty();
        result.IsAbstract.Should().BeFalse();
        result.IsSealed.Should().BeFalse();
        result.BaseClass.Should().BeNull();
    }
}
