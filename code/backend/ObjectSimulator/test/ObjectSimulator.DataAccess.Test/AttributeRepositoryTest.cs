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
        var @namespace = new Namespace("TestNamespace");
        var attribute = new SimulatedAttribute(
            name: "TestAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: new SimulatedType("int", @namespace),
            instanceType: new SimulatedType("int", @namespace));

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
        addedAttribute.ReferenceType.Should().NotBeNull();
        addedAttribute.ReferenceType.Name.Should().Be(attribute.ReferenceType.Name);
        addedAttribute.AccessType.Should().NotBeNull();
        addedAttribute.AccessType.Name.Should().Be(attribute.AccessType.Name);
    }

    [TestMethod]
    public void DeleteAttribute_ShouldRemoveAttributeFromDatabase()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");
        var attribute = new SimulatedAttribute(
            name: "TestAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: new SimulatedType("int", @namespace),
            instanceType: new SimulatedType("int", @namespace));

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

    [TestMethod]
    public void UpdateAttribute_ShouldUpdateAttributeInDatabase()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");
        var attribute = new SimulatedAttribute(
            name: "TestAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: new SimulatedType("int", @namespace),
            instanceType: new SimulatedType("int", @namespace));

        var newSimulatedType = new Class("NewType", false, false, null, @namespace);
        var newAccessType = new Access("private");

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(newSimulatedType);
        otherContext.SimulatedAttributes.Add(attribute);
        otherContext.SaveChanges();

        attribute.Name = "UpdatedAttribute";
        attribute.ReferenceType = newSimulatedType;
        attribute.AccessType = newAccessType;

        // Act
        _attributeRepository.Update(attribute);
        _context.SaveChanges();

        // Assert
        using var anotherContext = DbContextBuilder.BuildTestDbContext();

        var updatedAttribute = anotherContext.SimulatedAttributes.FirstOrDefault(a => a.Id == attribute.Id);

        updatedAttribute.Should().NotBeNull();
        updatedAttribute.Name.Should().Be("UpdatedAttribute");
        updatedAttribute.ReferenceType.Should().NotBeNull();
        updatedAttribute.ReferenceType.Name.Should().Be(newSimulatedType.Name);
        updatedAttribute.AccessType.Should().NotBeNull();
        updatedAttribute.AccessType.Name.Should().Be(newAccessType.Name);
    }

    [TestMethod]
    public void GetById_ShouldReturnAttribute_WhenAttributeExists()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");
        var attribute = new SimulatedAttribute(
            name: "TestAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: new SimulatedType("int", @namespace),
            instanceType: new SimulatedType("int", @namespace));

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedAttributes.Add(attribute);
        otherContext.SaveChanges();

        // Act
        var result = _attributeRepository.GetById(attribute.Id);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(attribute.Name);
    }

    [TestMethod]
    public void GetAllPublicStaticAttributes_ShouldReturnPublicStaticAttributes()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");
        var publicStaticAttribute = new SimulatedAttribute(
            name: "PublicStaticAttribute", isStatic: true,
            accessType: new Access("public"),
            referenceType: new SimulatedType("int", @namespace),
            instanceType: new SimulatedType("int", @namespace));

        var privateNonStaticAttribute = new SimulatedAttribute(
            name: "PrivateNonStaticAttribute", isStatic: false,
            accessType: new Access("private"),
            referenceType: new SimulatedType("int", @namespace),
            instanceType: new SimulatedType("int", @namespace));

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedAttributes.Add(publicStaticAttribute);
        otherContext.SimulatedAttributes.Add(privateNonStaticAttribute);
        otherContext.SaveChanges();

        // Act
        var result = _attributeRepository.GetAllPublicStaticAttributes();

        // Assert
        result.Should().ContainSingle(a => a.Name == publicStaticAttribute.Name);
        result.Should().NotContain(a => a.Name == privateNonStaticAttribute.Name);
    }

    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenAttributeIsUsedInClass()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");

        var referenceType = new SimulatedType("int", @namespace);
        var method = new CompositeMethod("Method1", false, false, false, false, false, referenceType, referenceType,
            new Access("public"));

        referenceType.AddMethod(method);

        var classType = new Class("TestClass", false, false, null, @namespace);
        var attribute = new SimulatedAttribute(
            name: "TestAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: referenceType,
            instanceType: referenceType);
        classType.AddAttribute(attribute);

        var classMethod = new CompositeMethod("Method2", false, false, false, false, false, classType, referenceType,
            new Access("public"));
        classMethod.AddInnerMethod(attribute.Name, method, []);


        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.AddRange(referenceType, method, classType, attribute, classMethod);
        otherContext.SaveChanges();

        // Act
        var result = _attributeRepository.IsBeingUsed(classType.Id, attribute.Name);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_WhenAttributeIsStaticAndIsBeingUsedInAnotherClass_ShouldReturnTrue()
    {
        // Arrange
        var @namespace = new Namespace("TestNamespace");

        var referenceType = new SimulatedType("int", @namespace);
        var method = new CompositeMethod("Method1", false, false, false, false, false, referenceType, referenceType,
            new Access("public"));

        referenceType.AddMethod(method);

        var classType = new Class("TestClass", false, false, null, @namespace);
        var attribute = new SimulatedAttribute(
            name: "TestAttribute", isStatic: true,
            accessType: new Access("public"),
            referenceType: referenceType,
            instanceType: referenceType);
        classType.AddAttribute(attribute);
        
        var otherClassType = new Class("OtherTestClass", false, false, null, @namespace);

        var classMethod = new CompositeMethod("Method2", false, false, false, false, false, otherClassType, referenceType,
            new Access("public"));
        var staticSource = $"{classType.Name}.{attribute.Name}";
        classMethod.AddInnerMethod(staticSource, method, []);

        using var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.AddRange(referenceType, method, classType, attribute, otherClassType, classMethod);
        otherContext.SaveChanges();

        // Act
        var result = _attributeRepository.IsBeingUsed(classType.Id, attribute.Name);

        // Assert
        result.Should().BeTrue();
    }
}
