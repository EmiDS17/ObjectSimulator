using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.DataAccess.Test.Utility;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class MethodRepositoryTest
{
    private readonly DbContext _context = DbContextBuilder.BuildTestDbContext();
    private IMethodRepository _methodRepository = null!;

    [TestInitialize]
    public void Setup()
    {
        _methodRepository = new MethodRepository(_context);
        _context.Database.EnsureCreated();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
    }

    [TestMethod]
    public void GetById_ShouldReturnMethod_WhenMethodExists()
    {
        // Arrange
        var returnType = new Class("ReturnType", false, false, null);
        var paramType = new Class("ParamType", false, false, null);
        var accessType = new Access("public");
        var declaringType = new Class("SimulatedType", false, false, null);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        
        otherContext.SimulatedTypes.AddRange(returnType, paramType, declaringType);
        otherContext.Accesses.Add(accessType);
        otherContext.SaveChanges();
        
        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: declaringType,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: [],
            localVariables: [],
            innerMethods: []
        );
        
        otherContext.Methods.Add(method);
        otherContext.SaveChanges();

        // Act
        var result = _methodRepository.GetById(method.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(method.Id);
        result.Name.Should().Be("TestMethod");
        result.IsAbstract.Should().BeFalse();
        result.IsSealed.Should().BeFalse();
        result.DeclaringType.Should().NotBeNull();
        result.DeclaringType.Id.Should().Be(declaringType.Id);
        result.DeclaringType.Name.Should().Be("SimulatedType");
        result.ReturnType.Should().NotBeNull();
        result.ReturnType.Id.Should().Be(returnType.Id);
        result.ReturnType.Name.Should().Be("ReturnType");
        result.AccessType.Should().NotBeNull();
        result.AccessType.Id.Should().Be(accessType.Id);
        result.AccessType.Name.Should().Be("public");
        result.Parameters.Should().BeEmpty();
        result.LocalVariables.Should().BeEmpty();
        result.InnerMethods.Should().BeEmpty();
    }
}
