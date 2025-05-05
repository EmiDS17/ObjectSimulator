using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.DataAccess.Test.Utility;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class ClassRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private IClassRepository _classRepository = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepository = new ClassRepository(_context);
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void AddClass_ShouldAddClassToDatabase()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null
        );

        // Act
        _classRepository.Add(classToAdd);
        _context.SaveChanges();

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var classes = otherContext.SimulatedTypes.ToList();

        classes.Should().HaveCount(1);

        var addedClass = (Class)classes.First();
        addedClass.Should().NotBeNull();
        addedClass.Id.Should().Be(classToAdd.Id);
        addedClass.Name.Should().Be("TestClass");
        addedClass.IsAbstract.Should().BeFalse();
        addedClass.IsSealed.Should().BeFalse();
    }

    [TestMethod]
    public void GetByName_ShouldReturnClass_WhenClassExists()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null
        );

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.GetByName(classToAdd.Name);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(classToAdd.Id);
        result.Name.Should().Be(classToAdd.Name);
    }
    
    [TestMethod]
    public void GetById_ShouldReturnClass_WhenClassExists()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null
        );

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.GetById(classToAdd.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(classToAdd.Id);
        result.Name.Should().Be(classToAdd.Name);
    }
}
