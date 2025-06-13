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

    private Namespace _namespace = new Namespace("TestNamespace");

    [TestInitialize]
    public void Setup()
    {
        _classRepository = new ClassRepository(_context);
        _context.Database.EnsureCreated();

        _namespace = new Namespace("TestNamespace");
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
            baseClass: null,
            @namespace: _namespace
        );

        // Act
        _classRepository.Add(classToAdd);
        _context.SaveChanges();

        // Assert
        using var otherContext = DbContextBuilder.BuildTestDbContext();

        var classes = otherContext.SimulatedTypes.ToList();

        classes.Should().HaveCount(1);

        var addedClass = (Class)classes[0];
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
            baseClass: null,
            @namespace: _namespace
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
            baseClass: null,
            @namespace: _namespace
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

    [TestMethod]
    public void GetAll_ShouldReturnAllClasses()
    {
        // Arrange
        var simulatedType = new SimulatedType("TestType", _namespace);

        var class1 = new Class(
            name: "TestClass1",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );
        var class2 = new Class(
            name: "TestClass2",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(class1);
        otherContext.SimulatedTypes.Add(class2);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.GetAll();

        // Assert
        result.Should().HaveCount(2);
        result.Should().ContainSingle(c => c.Name == class1.Name);
        result.Should().ContainSingle(c => c.Name == class2.Name);
        result.Should().NotContain(c => c.Name == simulatedType.Name);
    }

    [TestMethod]
    public void Delete_ShouldDeleteClass()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SaveChanges();

        // Act
        _classRepository.Delete(classToAdd);
        _context.SaveChanges();

        // Assert
        using var anotherContext = DbContextBuilder.BuildTestDbContext();
        var result = anotherContext.SimulatedTypes.ToList();

        result.Should().NotContain(c => c.Id == classToAdd.Id);
    }

    [TestMethod]
    public void Update_ShouldUpdateClass()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var baseClass = new Class(
            name: "BaseClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SaveChanges();

        var simulatedAttribute = new SimulatedAttribute(
            name: "SimulatedAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: new SimulatedType("int", _namespace),
            instanceType: new SimulatedType("int", _namespace));

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: classToAdd,
            returnSimulatedType: classToAdd,
            accessType: new Access("public")
        );

        classToAdd.Name = "UpdatedClass";
        classToAdd.IsAbstract = true;
        classToAdd.BaseClass = baseClass;
        classToAdd.Attributes.Add(simulatedAttribute);
        classToAdd.Methods.Add(method);

        // Act
        _classRepository.Update(classToAdd);
        _context.SaveChanges();

        // Assert
        using var anotherContext = DbContextBuilder.BuildTestDbContext();
        var result = anotherContext.SimulatedTypes.AsEnumerable()
            .First(c => c.Id == classToAdd.Id) as Class;

        result.Should().NotBeNull();
        result.Name.Should().Be("UpdatedClass");
        result.IsAbstract.Should().BeTrue();
        result.IsSealed.Should().BeFalse();
        result.BaseClass.Should().NotBeNull();
        result.BaseClass!.Name.Should().Be("BaseClass");
        result.Attributes.Should().ContainSingle(a => a.Name == simulatedAttribute.Name);
        result.Methods.Should().ContainSingle(m => m.Id == method.Id);
    }

    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsBaseClass()
    {
        // Arrange
        var baseClass = new Class(
            name: "BaseClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var derivedClass = new Class(
            name: "DerivedClass",
            isAbstract: false,
            isSealed: false,
            baseClass: baseClass,
            @namespace: _namespace
        );

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(baseClass);
        otherContext.SimulatedTypes.Add(derivedClass);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(baseClass.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_ShouldReturnTRue_WhenClassIsAttributeType()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var simulatedAttribute = new SimulatedAttribute(
            name: "SimulatedAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: classToAdd,
            instanceType: classToAdd);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SimulatedAttributes.Add(simulatedAttribute);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsParameterType()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: classToAdd,
            returnSimulatedType: classToAdd,
            accessType: new Access("public")
        );

        method.Parameters.Add(new Parameter("param", classToAdd));

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.Methods.Add(method);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsLocalVariableType()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: classToAdd,
            returnSimulatedType: classToAdd,
            accessType: new Access("public")
        );

        method.LocalVariables.Add(new LocalVariable("localVar", classToAdd, classToAdd));

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.Methods.Add(method);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsReturnType()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var otherClass = new Class(
            name: "OtherClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: otherClass,
            returnSimulatedType: classToAdd,
            accessType: new Access("public")
        );

        otherClass.Methods.Add(method);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SimulatedTypes.Add(otherClass);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsUsedInInnerMethodCall()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var otherClass = new Class(
            name: "OtherClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: otherClass,
            returnSimulatedType: otherClass,
            accessType: new Access("public")
        );

        otherClass.Methods.Add(method);

        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: classToAdd,
            returnSimulatedType: classToAdd,
            accessType: new Access("public")
        );

        method.AddInnerMethod("otherClass", innerMethod, []);
        classToAdd.Methods.Add(innerMethod);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SimulatedTypes.Add(otherClass);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }
    
    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsAttributeInstanceType()
    {
        // Arrange
        var interfaceToAdd = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );
        
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );
        
        classToAdd.Interfaces.Add(interfaceToAdd);

        var simulatedAttribute = new SimulatedAttribute(
            name: "SimulatedAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: interfaceToAdd,
            instanceType: classToAdd);

        classToAdd.Attributes.Add(simulatedAttribute);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SimulatedAttributes.Add(simulatedAttribute);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }
    
    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsLocalVariableInstanceType()
    {
        // Arrange
        var interfaceToAdd = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );
        
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );
        
        classToAdd.Interfaces.Add(interfaceToAdd);

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: interfaceToAdd,
            returnSimulatedType: interfaceToAdd,
            accessType: new Access("public")
        );

        method.LocalVariables.Add(new LocalVariable("localVar", interfaceToAdd, classToAdd));

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.Methods.Add(method);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }
    
    [TestMethod]
    public void IsBeingUsed_ShouldReturnTrue_WhenClassIsParameterInstanceType()
    {
        // Arrange
        var interfaceToAdd = new Interface(
            name: "TestInterface",
            @namespace: _namespace
        );
        
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );
        
        classToAdd.Interfaces.Add(interfaceToAdd);

        var method = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: interfaceToAdd,
            returnSimulatedType: interfaceToAdd,
            accessType: new Access("public")
        );
        
        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: interfaceToAdd,
            returnSimulatedType: interfaceToAdd,
            accessType: new Access("public")
        );
        innerMethod.Parameters.Add(new Parameter("param", interfaceToAdd));

        var parameterInstance = new ParameterInstance("param", classToAdd);
        
        method.AddInnerMethod("otherClass", innerMethod, [parameterInstance]);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.Methods.Add(method);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.IsBeingUsed(classToAdd.Id);

        // Assert
        result.Should().BeTrue();
    }

    [TestMethod]
    public void GetByAttributeId_ShouldReturnClass_WhenClassIsUsedInAttribute()
    {
        // Arrange
        var classToAdd = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: null,
            @namespace: _namespace
        );

        var simulatedAttribute = new SimulatedAttribute(
            name: "SimulatedAttribute", isStatic: false,
            accessType: new Access("public"),
            referenceType: classToAdd,
            instanceType: classToAdd);

        classToAdd.Attributes.Add(simulatedAttribute);

        var otherContext = DbContextBuilder.BuildTestDbContext();
        otherContext.SimulatedTypes.Add(classToAdd);
        otherContext.SimulatedAttributes.Add(simulatedAttribute);
        otherContext.SaveChanges();

        // Act
        var result = _classRepository.GetByAttributeId(simulatedAttribute.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(classToAdd.Id);
        result.Name.Should().Be(classToAdd.Name);
    }
}
