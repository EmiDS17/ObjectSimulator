using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ClassServiceTest
{
    private IClassService _classService = null!;
    private Mock<IClassRepository> _classRepositoryMock = null!;
    private Mock<IMethodRepository> _methodRepositoryMock = null!;

    private Class _testClass = null!;
    private Method _testMethod = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>(MockBehavior.Strict);
        _methodRepositoryMock = new Mock<IMethodRepository>(MockBehavior.Strict);
        _classService = new ClassService(_classRepositoryMock.Object, _methodRepositoryMock.Object);

        var objectClass = new Class("Object", false, false, null);

        _testClass = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: objectClass
        );

        _testMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        _testClass.AddMethod(_testMethod);
    }

    [TestMethod]
    public void GetAllClasses_ShouldReturnAllClasses()
    {
        // Arrange
        var anotherClass = new Class("AnotherClass", false, false, null);

        var dto1 = new ClassBasicInfoDto(_testClass.Id, _testClass.Name);
        var dto2 = new ClassBasicInfoDto(anotherClass.Id, anotherClass.Name);

        _classRepositoryMock.Setup(repo => repo.GetAll())
            .Returns([_testClass, anotherClass]).Verifiable();

        // Act
        var result = _classService.GetAllClasses();

        // Assert
        result.Classes.Should().HaveCount(2);
        result.Classes[0].Should().BeEquivalentTo(dto1);
        result.Classes[1].Should().BeEquivalentTo(dto2);
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetClass_ShouldReturnClassById()
    {
        // Arrange
        var classId = _testClass.Id;
        var expectedDto = Class.ToDto(_testClass);

        _classRepositoryMock.Setup(repo => repo.GetById(classId))
            .Returns(_testClass).Verifiable();

        // Act
        var result = _classService.GetClass(classId);

        // Assert
        result.Should().BeEquivalentTo(expectedDto);
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetClass_WhenMethodsHaveVariables_ShouldIncludeThem()
    {
        // Arrange
        var classId = _testClass.Id;
        _testMethod.AddLocalVariable(new LocalVariable("localVar", new SimulatedType("int")));
        var expectedDto = Class.ToDto(_testClass);

        _classRepositoryMock.Setup(repo => repo.GetById(classId))
            .Returns(_testClass).Verifiable();

        // Act
        var result = _classService.GetClass(classId);

        // Assert
        result.Should().BeEquivalentTo(expectedDto);
        result.Methods[0].LocalVariables.Should().HaveCount(1);
        result.Methods[0].LocalVariables[0].Name.Should().Be("localVar");
        result.Methods[0].LocalVariables[0].SimulatedType.Name.Should().Be("int");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetClass_WhenMethodsHaveInnerMethods_ShouldIncludeThem()
    {
        // Arrange
        var classId = _testClass.Id;
        var innerMethod = new CompositeMethod(
            name: "InnerMethod",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: _testClass,
            returnSimulatedType: new SimulatedType("void"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        _testMethod.AddInnerMethod("source", innerMethod);
        var expectedDto = Class.ToDto(_testClass);

        _classRepositoryMock.Setup(repo => repo.GetById(classId))
            .Returns(_testClass).Verifiable();

        // Act
        var result = _classService.GetClass(classId);

        // Assert
        result.Should().BeEquivalentTo(expectedDto);
        result.Methods[0].InnerMethods.Should().HaveCount(1);
        result.Methods[0].InnerMethods[0].MethodName.Should().Be("InnerMethod");
        result.Methods[0].InnerMethods[0].Source.Should().Be("source");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetClass_WhenClassDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var classId = 999;

        _classRepositoryMock.Setup(repo => repo.GetById(classId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _classService.GetClass(classId);
        
        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage($"Class with ID {classId} not found.");
    }
}
