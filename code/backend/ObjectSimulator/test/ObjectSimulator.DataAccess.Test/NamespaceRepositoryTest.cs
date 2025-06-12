using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.DataAccess.Test.Utility;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class NamespaceRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private INamespaceRepository _namespaceRepository = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _namespaceRepository = new NamespaceRepository(_context);
        _context.Database.EnsureCreated();
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }
    
    [TestMethod]
    public void Add_Namespace_ShouldAddToDatabase()
    {
        // Arrange
        var testNamespace = new Namespace("TestNamespace");

        // Act
        _namespaceRepository.Add(testNamespace);
        _context.SaveChanges();

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var namespaces = otherContext.Set<Namespace>().ToList();
        
        namespaces.Should().HaveCount(1);
        
        var retrievedNamespace = namespaces.First();
        retrievedNamespace.Name.Should().Be("TestNamespace");
    }
    
    [TestMethod]
    public void GetByName_ExistingNamespace_ShouldReturnNamespace()
    {
        // Arrange
        var namespaceName = "TestNamespace";
        var testNamespace = new Namespace(namespaceName);
        
        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Namespaces.Add(testNamespace);
        otherContext.SaveChanges();

        // Act
        var retrievedNamespace = _namespaceRepository.GetByName(namespaceName);

        // Assert
        retrievedNamespace.Should().NotBeNull();
        retrievedNamespace.Name.Should().Be(namespaceName);
        retrievedNamespace.Id.Should().Be(testNamespace.Id);
    }
}
