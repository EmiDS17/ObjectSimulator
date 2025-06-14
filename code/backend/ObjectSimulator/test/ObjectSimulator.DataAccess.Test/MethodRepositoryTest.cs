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

    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _methodRepository = new MethodRepository(_context);
        _context.Database.EnsureCreated();

        _testNamespace = new Namespace("TestNamespace");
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
        var returnType = new Class("ReturnType", false, false, null, _testNamespace);
        var paramType = new Class("ParamType", false, false, null, _testNamespace);
        var accessType = new Access("public");
        var declaringType = new Class("SimulatedType", false, false, null, _testNamespace);

        var otherContext = DbContextBuilder.BuildTestDbContext();

        otherContext.SimulatedTypes.AddRange(returnType, paramType, declaringType);
        otherContext.Accesses.Add(accessType);
        otherContext.SaveChanges();

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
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

    [TestMethod]
    public void Update_ShouldUpdateMethod_WhenMethodExists()
    {
        // Arrange
        var returnType = new Class("ReturnType", false, false, null, _testNamespace);
        var paramType = new Class("ParamType", false, false, null, _testNamespace);
        var declaringType = new Class("SimulatedType", false, false, null, _testNamespace);
        var variableType = new Class("VariableType", false, false, null, _testNamespace);
        var innerMethodType = new Class("InnerMethodType", false, false, null, _testNamespace);
        var accessType = new Access("public");

        var otherContext = DbContextBuilder.BuildTestDbContext();

        otherContext.SimulatedTypes.AddRange(returnType, paramType, declaringType, variableType, innerMethodType);
        ;
        otherContext.Accesses.Add(accessType);
        otherContext.SaveChanges();

        var parameter = new Parameter(
            name: "param",
            referenceType: paramType
        );

        var localVariable = new LocalVariable(
            name: "localVar",
            referenceType: variableType,
            instanceType: variableType
        );

        otherContext.Parameters.Add(parameter);
        otherContext.LocalVariables.Add(localVariable);

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: innerMethodType,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: [],
            localVariables: [],
            innerMethods: []
        );

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: declaringType,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: [],
            localVariables: [],
            innerMethods: []
        );

        otherContext.Methods.Add(method);
        otherContext.Methods.Add(innerMethod);
        otherContext.SaveChanges();

        // Act
        method.AddParameter(parameter);
        method.AddLocalVariable(localVariable);
        method.AddInnerMethod("base", innerMethod, []);
        _methodRepository.Update(method);
        _context.SaveChanges();

        // Assert
        var updatedMethod = otherContext.Methods.First(m => m.Id == method.Id);

        updatedMethod.Parameters.Should().HaveCount(1);
        updatedMethod.Parameters[0].Name.Should().Be("param");
        updatedMethod.Parameters[0].ReferenceType.Id.Should().Be(paramType.Id);
        updatedMethod.Parameters[0].ReferenceType.Name.Should().Be("ParamType");

        updatedMethod.LocalVariables.Should().HaveCount(1);
        updatedMethod.LocalVariables[0].Name.Should().Be("localVar");
        updatedMethod.LocalVariables[0].ReferenceType.Id.Should().Be(variableType.Id);
        updatedMethod.LocalVariables[0].ReferenceType.Name.Should().Be("VariableType");

        updatedMethod.InnerMethods.Should().HaveCount(1);
        updatedMethod.InnerMethods[0].Source.Should().Be("base");
        updatedMethod.InnerMethods[0].InnerMethod.Should().NotBeNull();
        updatedMethod.InnerMethods[0].InnerMethod.Id.Should().Be(innerMethod.Id);
    }

    [TestMethod]
    public void CheckIfIsUsed_ShouldReturnTrue_WhenMethodIsUsedInAnotherMethod()
    {
        // Arrange
        var returnType = new Class("ReturnType", false, false, null, _testNamespace);
        var declaringType = new Class("SimulatedType", false, false, null, _testNamespace);
        var accessType = new Access("public");

        var otherContext = DbContextBuilder.BuildTestDbContext();

        otherContext.SimulatedTypes.AddRange(returnType, declaringType);
        otherContext.Accesses.Add(accessType);
        otherContext.SaveChanges();

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: declaringType,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: [],
            localVariables: [],
            innerMethods: []
        );

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: declaringType,
            returnSimulatedType: returnType,
            accessType: accessType,
            parameters: [],
            localVariables: [],
            innerMethods: []
        );

        method.AddInnerMethod("this", innerMethod, []);

        otherContext.Methods.Add(method);
        otherContext.Methods.Add(innerMethod);
        otherContext.SaveChanges();

        // Act
        var result = _methodRepository.CheckIfIsUsed(innerMethod.Id);

        // Assert
        result.Should().BeTrue();
    }
}
