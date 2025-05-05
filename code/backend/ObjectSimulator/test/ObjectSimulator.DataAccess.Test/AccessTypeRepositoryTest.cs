using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.DataAccess.Test.Utility;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class AccessTypeRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private IAccessTypeRepository _accessTypeRepository = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _accessTypeRepository = new AccessTypeRepository(_context);
        _context.Database.EnsureCreated();
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }
    
    [TestMethod]
    public void GetAccessByName_ShouldReturnAccess_WhenAccessExists()
    {
        // Arrange
        var access = new Access("public");
        
        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Accesses.Add(access);
        otherContext.SaveChanges();

        // Act
        var result = _accessTypeRepository.GetAccessByName(access.Name);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(access.Name);
    }
    
    [TestMethod]
    public void GetAccessById_ShouldReturnAccess_WhenAccessExists()
    {
        // Arrange
        var access = new Access("public");
        
        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.Accesses.Add(access);
        otherContext.SaveChanges();

        // Act
        var result = _accessTypeRepository.GetAccessById(access.Id);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(access.Name);
    }
}
