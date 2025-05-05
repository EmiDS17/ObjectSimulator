using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.DataAccess.Test.Utility;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class AttributeRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private IAttributeRepository _attributeRepository = null!;
    
    [TestInitialize]
    public void Setup()
    {
        _attributeRepository = new AttributeRepository(_context);
        _context.Database.EnsureCreated();
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }
    
    [TestMethod]
    public void AddAttribute_ShouldAddAttributeToDatabase()
    {
        // Arrange
        var attribute = new SimulatedAttribute(
            name: "TestAttribute",
            simulatedType: new SimulatedType("int"),
            accessType: new Access("public"));

        // Act
        _attributeRepository.Add(attribute);
        _context.SaveChanges();
        
        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();
        
        var attributes = otherContext.SimulatedAttributes.ToList();

        attributes.Should().HaveCount(1);
        
        var addedAttribute = attributes.First();
        addedAttribute.Should().NotBeNull();
        addedAttribute.Id.Should().Be(attribute.Id);
        addedAttribute.Name.Should().Be(attribute.Name);
        addedAttribute.SimulatedType.Should().NotBeNull();
        addedAttribute.SimulatedType.Name.Should().Be(attribute.SimulatedType.Name);
        addedAttribute.AccessType.Should().NotBeNull();
        addedAttribute.AccessType.Name.Should().Be(attribute.AccessType.Name);
    }
    
    [TestMethod]
    public void DeleteAttribute_ShouldRemoveAttributeFromDatabase()
    {
        // Arrange
        var attribute = new SimulatedAttribute(
            name: "TestAttribute",
            simulatedType: new SimulatedType("int"),
            accessType: new Access("public"));

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedAttributes.Add(attribute);
        otherContext.SaveChanges();
        
        // Act
        _attributeRepository.Delete(attribute);
        _context.SaveChanges();
        
        // Assert
        using var anotherContext = DbContextBuilder.BuildTestDbContext();
        
        var attributes = anotherContext.SimulatedAttributes.ToList();

        attributes.Should().NotContain(a => a.Id == attribute.Id);
    }
}
