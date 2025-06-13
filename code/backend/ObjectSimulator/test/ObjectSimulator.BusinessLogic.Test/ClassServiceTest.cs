using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ClassServiceTest
{
    private Mock<IClassRepository> _classRepositoryMock = null!;
    private Mock<IClassBuilder> _classBuilderMock = null!;
    private ClassService _classService = null!;
    private Mock<IAccessTypeRepository> _accessTypeRepositoryMock = null!;
    private Mock<IMethodRepository> _methodRepositoryMock = null!;
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepositoryMock = null!;
    private Mock<IInterfaceRepository> _interfaceRepositoryMock = null!;
    private Mock<IMethodFactory> _methodFactoryMock = null!;
    private Mock<IMethodConstructionHelper> _methodConstructionHelperMock = null!;
    private Mock<ITransformersRepository> _transformersRepositoryMock = null!;
    private Mock<INamespaceRepository> _namespaceRepositoryMock = null!;

    private Class _objectClass = null!;
    private Class _testClass = null!;
    private Method _testMethod = null!;
    private Namespace _testNamespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>(MockBehavior.Strict);
        _classBuilderMock = new Mock<IClassBuilder>(MockBehavior.Strict);
        _accessTypeRepositoryMock = new Mock<IAccessTypeRepository>(MockBehavior.Strict);
        _methodRepositoryMock = new Mock<IMethodRepository>(MockBehavior.Strict);
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>(MockBehavior.Strict);
        _interfaceRepositoryMock = new Mock<IInterfaceRepository>(MockBehavior.Strict);
        _methodFactoryMock = new Mock<IMethodFactory>(MockBehavior.Strict);
        _methodConstructionHelperMock = new Mock<IMethodConstructionHelper>(MockBehavior.Strict);
        _transformersRepositoryMock = new Mock<ITransformersRepository>();
        _namespaceRepositoryMock = new Mock<INamespaceRepository>(MockBehavior.Strict);
        _classService = new ClassService(_classRepositoryMock.Object, _classBuilderMock.Object,
            _accessTypeRepositoryMock.Object, _methodRepositoryMock.Object, _simulatedTypeRepositoryMock.Object,
            _interfaceRepositoryMock.Object,
            _methodFactoryMock.Object, _transformersRepositoryMock.Object, _namespaceRepositoryMock.Object);

        _testNamespace = new Namespace("TestNamespace");

        _objectClass = new Class("Object", false, false, null, _testNamespace) { Id = Class.ObjectClassId };

        _testClass = new Class(
            name: "TestClass",
            isAbstract: false,
            isSealed: false,
            baseClass: _objectClass,
            @namespace: _testNamespace
        );

        _testMethod = new CompositeMethod(
            name: "TestMethod",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        _testClass.AddMethod(_testMethod);
    }


    #region CreateClass

    [TestMethod]
    public void CreateClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var baseclass = new Class("BaseClass", false, false, null, _testNamespace);
        var classData = new AddClassInitialDataArgs("Class", false, false, baseclass.Name, _testNamespace.Name);
        var accessType = new Access("public");
        var isStatic = false;
        var attributeDto = new AddAttributeArgs("attribute", false, "string", "string", accessType.Id);
        var attributes = new List<AddAttributeArgs> { attributeDto };
        var methodDto = new AddMethodArgs("TestMethod", false, false, false, false, false, "string", accessType.Name, [], [], []);
        var methods = new List<AddMethodArgs> { methodDto };

        var simulatedType = new SimulatedType(attributeDto.InstanceType, _testNamespace);

        var returnedClass = new Class(
            classData.Name!,
            classData.IsAbstract,
            classData.IsSealed,
            baseclass,
            _testNamespace
        );

        _classRepositoryMock.Setup(cr => cr.GetByName(classData.BaseClass!)).Returns(baseclass)
            .Verifiable();

        _namespaceRepositoryMock.Setup(x => x.GetByName(classData.NamespaceName!)).Returns(_testNamespace)
            .Verifiable();

        _classBuilderMock.Setup(x => x.Reset())
            .Verifiable();

        _classBuilderMock.Setup(x =>
                x.SetInitialValues(classData.Name!, classData.IsAbstract, classData.IsSealed, baseclass,
                    _testNamespace))
            .Verifiable();

        _classBuilderMock.Setup(x => x.AddAttribute(attributeDto.Name, isStatic, simulatedType,
            simulatedType, accessType)).Verifiable();

        _classBuilderMock.Setup(x => x.GetClass()).Returns(returnedClass)
            .Verifiable();

        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(attributeDto.InstanceType)).Returns(simulatedType)
            .Verifiable();

        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(attributeDto.ReferenceType))
            .Returns(simulatedType).Verifiable();

        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(accessType.Id)).Returns(accessType)
            .Verifiable();

        _classBuilderMock.Setup(cb => cb.AddAttribute(attributeDto.Name, isStatic,
                simulatedType,
                simulatedType,
                accessType))
            .Verifiable();

        _classBuilderMock.Setup(cb => cb.GetClass()).Returns(returnedClass)
            .Verifiable();

        _methodFactoryMock.Setup(m => m.CreateMethod(returnedClass, methodDto))
            .Returns(_testMethod).Verifiable();

        _classBuilderMock.Setup(cb => cb.AddMethod(_testMethod))
            .Verifiable();

        _classRepositoryMock.Setup(cr => cr.Add(returnedClass))
            .Verifiable();

        // Act

        Class ret = _classService.CreateClass(classData, attributes, methods);

        // Assert
        ret.Should().NotBeNull();
        ret.Name.Should().Be(classData.Name);
        ret.IsAbstract.Should().Be(classData.IsAbstract);
        ret.IsSealed.Should().Be(classData.IsSealed);
        ret.BaseClass.Should().Be(baseclass);
        ret.Namespace.Should().Be(_testNamespace);
        _testNamespace.SimulatedTypes[0].Namespace.Should().Be(_testNamespace);
        _classBuilderMock.VerifyAll();
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessTypeRepositoryMock.VerifyAll();
        _methodFactoryMock.VerifyAll();
        _namespaceRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateClass_WhenNamespaceNotFound_ShouldThrowException()
    {
        // Arrange
        var classData = new AddClassInitialDataArgs("Class", false, false, null, "NonExistentNamespace");

        _classRepositoryMock.Setup(cr => cr.GetById(Class.ObjectClassId)).Returns(_objectClass)
            .Verifiable();

        _namespaceRepositoryMock.Setup(nr => nr.GetByName(classData.NamespaceName!))
            .Returns((Namespace?)null).Verifiable();

        // Act
        Action act = () => _classService.CreateClass(classData, [], []);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Namespace {classData.NamespaceName} not found.");
        _classRepositoryMock.VerifyAll();
        _namespaceRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateClass_WhenBaseClassNotFound_ShouldThrowException()
    {
        // Arrange
        var classData = new AddClassInitialDataArgs("Class", false, false, "NonExistentBaseClass");

        _classRepositoryMock.Setup(cr => cr.GetByName(classData.BaseClass!)).Returns((Class?)null)
            .Verifiable();

        // Act
        Action act = () => _classService.CreateClass(classData, [], []);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Base class {classData.BaseClass} not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateClass_WhenBaseClassIsNull_ShouldUseObjectClass()
    {
        // Arrange
        var classData = new AddClassInitialDataArgs("Class");
        var accessType = new Access("public");
        var attributeDto = new AddAttributeArgs("attribute", false, "string", "string", accessType.Id);
        var attributes = new List<AddAttributeArgs> { attributeDto };
        var methodDto = new AddMethodArgs("TestMethod", false, false, false, false, false, "string", accessType.Name, [], [], []);
        var methods = new List<AddMethodArgs> { methodDto };

        var simulatedType = new SimulatedType(attributeDto.InstanceType, _testNamespace);

        var returnedClass = new Class(
            classData.Name!,
            classData.IsAbstract,
            classData.IsSealed,
            _objectClass,
            _testNamespace
        );

        _classRepositoryMock.Setup(cr => cr.GetById(Class.ObjectClassId)).Returns(_objectClass)
            .Verifiable();

        _namespaceRepositoryMock.Setup(x => x.GetByName(classData.NamespaceName!)).Returns(_testNamespace)
            .Verifiable();

        _classBuilderMock.Setup(x => x.Reset())
            .Verifiable();

        _classBuilderMock.Setup(x =>
                x.SetInitialValues(classData.Name!, classData.IsAbstract, classData.IsSealed, _objectClass,
                    _testNamespace))
            .Verifiable();
        _classBuilderMock.Setup(x => x.AddAttribute(attributeDto.Name, false, simulatedType,
            simulatedType, accessType)).Verifiable();

        _classBuilderMock.Setup(x => x.GetClass()).Returns(returnedClass)
            .Verifiable();

        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(attributeDto.InstanceType)).Returns(simulatedType)
            .Verifiable();

        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(attributeDto.ReferenceType))
            .Returns(simulatedType).Verifiable();

        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(accessType.Id)).Returns(accessType)
            .Verifiable();

        _classBuilderMock.Setup(cb => cb.AddAttribute(attributeDto.Name, false,
                simulatedType,
                simulatedType,
                accessType))
            .Verifiable();

        _classBuilderMock.Setup(cb => cb.GetClass()).Returns(returnedClass)
            .Verifiable();

        _methodFactoryMock.Setup(m => m.CreateMethod(returnedClass, methodDto))
            .Returns(_testMethod).Verifiable();

        _classBuilderMock.Setup(cb => cb.AddMethod(_testMethod))
            .Verifiable();

        _classRepositoryMock.Setup(cr => cr.Add(returnedClass))
            .Verifiable();

        // Act

        Class ret = _classService.CreateClass(classData, attributes, methods);

        // Assert
        ret.Should().NotBeNull();
        ret.Name.Should().Be(classData.Name);
        ret.IsAbstract.Should().Be(classData.IsAbstract);
        ret.IsSealed.Should().Be(classData.IsSealed);
        ret.BaseClass.Should().Be(_objectClass);
        _classBuilderMock.VerifyAll();
        _classRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessTypeRepositoryMock.VerifyAll();
        _methodFactoryMock.VerifyAll();
        _namespaceRepositoryMock.VerifyAll();
    }

    #endregion

    #region DeleteClass

    [TestMethod]
    public void DeleteClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var className = "Class";
        var @class = new Class(className, false, false, _objectClass, _testNamespace) { Id = 1 };

        _classRepositoryMock.Setup(x => x.GetById(@class.Id)).Returns(@class).Verifiable();

        _classRepositoryMock.Setup(c => c.IsBeingUsed(@class.Id)).Returns(false).Verifiable();

        _classRepositoryMock.Setup(x => x.Delete(@class)).Verifiable();

        // Act
        _classService.DeleteClass(@class.Id);

        // Assert
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteClass_ShouldThrowException_WhenClassIsBeingUsed()
    {
        // Arrange
        var className = "Class";
        var @class = new Class(className, false, false, _objectClass, _testNamespace) { Id = 1 };

        _classRepositoryMock.Setup(x => x.GetById(@class.Id)).Returns(@class);
        _classRepositoryMock.Setup(x => x.IsBeingUsed(@class.Id)).Returns(true);

        // Act
        Action act = () => _classService.DeleteClass(@class.Id);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot delete a class that is being used by other class.");
    }

    [TestMethod]
    public void DeleteClass_ShouldThrowException_WhenClassDoesNotExist()
    {
        // Arrange
        var classId = 999;
        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns((Class?)null);

        // Act
        Action act = () => _classService.DeleteClass(classId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Class not found.");
    }

    #endregion

    #region ModifyClass

    [TestMethod]
    public void ModifyClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var baseClass = new Class("BaseClass", false, false, null, _testNamespace);
        var @class = new Class("Class", false, false, null, _testNamespace) { Id = 1 };
        var newNamespace = new Namespace("NewNamespace");
        var modifiedClassData = new AddClassInitialDataArgs("Class2", false, true, baseClass.Name, newNamespace.Name);

        _classRepositoryMock.Setup(x => x.GetById(@class.Id)).Returns(@class).Verifiable();

        _classRepositoryMock.Setup(x => x.IsBeingUsed(@class.Id)).Returns(false).Verifiable();

        _classRepositoryMock.Setup(x => x.GetByName(baseClass.Name)).Returns(baseClass).Verifiable();

        _namespaceRepositoryMock.Setup(x => x.GetByName(newNamespace.Name)).Returns(newNamespace).Verifiable();

        _classRepositoryMock.Setup(x => x.Update(@class)).Verifiable();

        // Act
        _classService.ModifyClass(@class.Id, modifiedClassData);

        //Assert
        @class.Name.Should().Be(modifiedClassData.Name);
        @class.IsAbstract.Should().Be(modifiedClassData.IsAbstract);
        @class.IsSealed.Should().Be(modifiedClassData.IsSealed);
        @class.BaseClass.Should().Be(baseClass);
        @class.Namespace.Should().Be(newNamespace);
        _classRepositoryMock.VerifyAll();
        _namespaceRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ModifyClass_ThrowsException_IfClassIsFatherAndAffectsChildren()
    {
        // Arrange
        var baseClass = new Class("baseClass", false, false, null, _testNamespace) { Id = 1 };
        _ = new Class("class", false, false, baseClass, _testNamespace) { Id = 2 };
        var classData = new AddClassInitialDataArgs(baseClass.Name);

        _classRepositoryMock.Setup(x => x.GetById(baseClass.Id)).Returns(baseClass).Verifiable();

        _classRepositoryMock.Setup(x => x.IsBeingUsed(baseClass.Id)).Returns(true).Verifiable();

        // Act
        Action act = () => _classService.ModifyClass(baseClass.Id, classData);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot modify a class that is being used by other class.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ModifyClass_ThrowsException_IfClassDoesNotExist()
    {
        // Arrange
        var classId = 999;
        var classData = new AddClassInitialDataArgs("Class2");
        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns((Class?)null);

        // Act
        Action act = () => _classService.ModifyClass(classId, classData);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Class not found.");
    }

    [TestMethod]
    public void ModifyClass_WhenNewBaseClassDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var classId = _testClass.Id;
        var classData = new AddClassInitialDataArgs("Class2", false, false, "NonExistentBaseClass");

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns(_testClass).Verifiable();

        _classRepositoryMock.Setup(x => x.IsBeingUsed(_testClass.Id)).Returns(false).Verifiable();

        _classRepositoryMock.Setup(x => x.GetByName(classData.BaseClass!)).Returns((Class?)null).Verifiable();

        // Act
        Action act = () => _classService.ModifyClass(classId, classData);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Base class {classData.BaseClass} not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ModifyClass_WhenNewNamespaceDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var classId = _testClass.Id;
        var classData = new AddClassInitialDataArgs("Class2", false, false, null, "NonExistentNamespace");
        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns(_testClass).Verifiable();

        _classRepositoryMock.Setup(x => x.IsBeingUsed(_testClass.Id)).Returns(false).Verifiable();

        _namespaceRepositoryMock.Setup(nr => nr.GetByName(classData.NamespaceName!))
            .Returns((Namespace?)null).Verifiable();

        // Act
        Action act = () => _classService.ModifyClass(classId, classData);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Namespace {classData.NamespaceName} not found.");
        _classRepositoryMock.VerifyAll();
        _namespaceRepositoryMock.VerifyAll();
    }

    #endregion

    [TestMethod]
    public void GetAllClasses_ShouldReturnAllClasses()
    {
        // Arrange
        var anotherClass = new Class("AnotherClass", false, false, null, _testNamespace);

        var dto1 = new ClassBasicInfoDto(_testClass.Id, _testClass.Name);
        var dto2 = new ClassBasicInfoDto(anotherClass.Id, anotherClass.Name);

        _classRepositoryMock.Setup(repo => repo.GetAll())
            .Returns([_testClass, anotherClass]).Verifiable();

        // Act
        ClassListDto result = _classService.GetAllClasses();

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
        ClassDto? expectedDto = Class.ToDto(_testClass);

        _classRepositoryMock.Setup(repo => repo.GetById(classId))
            .Returns(_testClass).Verifiable();

        // Act
        ClassDto result = _classService.GetClass(classId);

        // Assert
        result.Should().BeEquivalentTo(expectedDto);
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void GetClass_WhenMethodsHaveVariables_ShouldIncludeThem()
    {
        // Arrange
        var classId = _testClass.Id;
        var simulatedType = new SimulatedType("int", _testNamespace);
        _testMethod.AddLocalVariable(new LocalVariable("localVar", simulatedType, simulatedType));
        ClassDto? expectedDto = Class.ToDto(_testClass);

        _classRepositoryMock.Setup(repo => repo.GetById(classId))
            .Returns(_testClass).Verifiable();

        // Act
        ClassDto result = _classService.GetClass(classId);

        // Assert
        result.Should().BeEquivalentTo(expectedDto);
        result.Methods[0].LocalVariables.Should().HaveCount(1);
        result.Methods[0].LocalVariables[0].Name.Should().Be("localVar");
        result.Methods[0].LocalVariables[0].ReferenceType.Name.Should().Be("int");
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
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: _testClass,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );

        _testMethod.AddInnerMethod("source", innerMethod);
        ClassDto? expectedDto = Class.ToDto(_testClass);

        _classRepositoryMock.Setup(repo => repo.GetById(classId))
            .Returns(_testClass).Verifiable();

        // Act
        ClassDto result = _classService.GetClass(classId);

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
        Func<ClassDto> act = () => _classService.GetClass(classId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Class with ID {classId} not found.");
    }

    [TestMethod]
    public void ExecuteMethod_When_ReferenceTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 999;
        var objectId = 1;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Reference type with ID {referenceId} not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenObjectTypeDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 999;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns((Class?)null).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Object type with ID {objectId} not found.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenCannotInstantiateObjectFromThatReferenceType_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, null, _testNamespace);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"Cannot initialize an object of type {objectClass.Name} from {referenceClass.Name}.");
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenMethodDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 999;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, referenceClass, _testNamespace);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns((Method?)null).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Method with ID {methodId} not found.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenMethodCannotBeCalledFromReferenceType_ShouldThrowException()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, referenceClass, _testNamespace);
        var method = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );
        objectClass.AddMethod(method);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns(method).Verifiable();

        // Act
        var act = () => _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage($"This method is not accessible from {referenceClass.Name}.");
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ExecuteMethod_WhenDataIsValid_ShouldReturnExecutedMethodResultDto()
    {
        // Arrange
        var referenceId = 1;
        var objectId = 2;
        var methodId = 1;

        var executeMethodDto = new ExecuteMethodDto(objectId, methodId);

        var referenceClass = new Class("ReferenceClass", false, false, null, _testNamespace);
        var objectClass = new Class("ObjectClass", false, false, referenceClass, _testNamespace);
        var method = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void", _testNamespace),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );
        referenceClass.AddMethod(method);

        _classRepositoryMock.Setup(repo => repo.GetById(referenceId))
            .Returns(referenceClass).Verifiable();
        _classRepositoryMock.Setup(repo => repo.GetById(objectId))
            .Returns(objectClass).Verifiable();
        _methodRepositoryMock.Setup(repo => repo.GetById(methodId))
            .Returns(method).Verifiable();
        var stringTransformerMock = new Mock<AbstractTransformer>();
        stringTransformerMock.Setup(s => s.Transform(It.IsAny<string>()))
            .Returns(new ExecutedMethodResultDto("ReferenceClass.Method()"));
        _transformersRepositoryMock.Setup(t => t.GetTransformerByName(null)).Returns(stringTransformerMock.Object);

        var referenceCall = referenceClass.Name + ".";
        var expectedString = $"{referenceCall}{method.Execute()}";

        // Act
        var result = _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ExecutedMethodResultDto>();
        result.ResultType.Should().Be(ExecuteMethodResultTypeDto.String);
        result.Result.Should().Be(expectedString);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
        _transformersRepositoryMock.VerifyAll();
        stringTransformerMock.VerifyAll();
    }

    [TestMethod]
    public void ImplementInterface_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var classId = _testClass.Id;
        var interfaceName = "IExampleInterface";
        var referenceType = new SimulatedType("string", _testNamespace);

        var parameterArgs = new AddParameterArgs("param1", referenceType.Name);
        var localVariableArgs = new AddLocalVariableArgs("localVar", referenceType.Name, referenceType.Name);
        var innerMethodCallArgs = new AddInnerMethodCallArgs(_testMethod.Id, "this");

        var methodArgs = new AddMethodArgs(
            methodName: "Method1",
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            returnTypeName: referenceType.Name,
            accessTypeName: "public",
            parameters: [parameterArgs],
            localVariables: [localVariableArgs],
            innerMethodCalls: [innerMethodCallArgs]
        );

        var parameter = new Parameter(
            name: parameterArgs.ParameterName,
            simulatedType: referenceType
        );
        var localVariable = new LocalVariable(localVariableArgs.LocalVariableName, referenceType, referenceType);

        var interfaceMethod = new CompositeMethod(
            name: methodArgs.MethodName,
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: referenceType,
            accessType: new Access("public"),
            parameters: [parameter]
        );

        var @interface = new Interface(
            name: interfaceName,
            @namespace: _testNamespace
        );
        @interface.AddMethod(interfaceMethod);

        var methodToImplement = new CompositeMethod(
            name: methodArgs.MethodName,
            isAbstract: false,
            isSealed: false, isStatic: false, isVirtual: false, isOverride: false,
            declaringSimulatedType: null,
            returnSimulatedType: referenceType,
            accessType: new Access("public"),
            parameters: [parameter],
            localVariables: [localVariable]
        );
        methodToImplement.AddInnerMethod("this", _testMethod);

        var implementInterfaceArgs = new ImplementInterfaceArgs(
            interfaceName: interfaceName,
            methods: [methodArgs]
        );

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns(_testClass);

        _interfaceRepositoryMock.Setup(x => x.GetByName(interfaceName)).Returns(@interface);

        _methodFactoryMock.Setup(x => x.CreateMethod(_testClass, methodArgs))
            .Returns(methodToImplement).Verifiable();

        _classRepositoryMock.Setup(x => x.Update(_testClass)).Verifiable();

        // Act
        var act = () => _classService.ImplementInterface(classId, implementInterfaceArgs);

        // Assert
        act.Should().NotThrow();
        _testClass.Interfaces.Should().Contain(@interface);
        _testClass.Methods.Should().Contain(methodToImplement);
        var addedMethod = _testClass.Methods[1];
        addedMethod.Name.Should().Be(methodToImplement.Name);
        addedMethod.Parameters.Should()
            .ContainSingle(p => p.Name == parameter.Name && p.SimulatedType.Name == referenceType.Name);
        addedMethod.LocalVariables.Should().ContainSingle(lv =>
            lv.Name == localVariable.Name && lv.ReferenceType.Name == referenceType.Name);
        _classRepositoryMock.VerifyAll();
        _interfaceRepositoryMock.VerifyAll();
        _methodFactoryMock.VerifyAll();
        _methodConstructionHelperMock.VerifyAll();
    }

    [TestMethod]
    public void ImplementInterface_ShouldThrowException_WhenClassDoesNotExist()
    {
        // Arrange
        var classId = 999;
        var implementInterfaceArgs = new ImplementInterfaceArgs("IExampleInterface", []);

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns((Class?)null);

        // Act
        var act = () => _classService.ImplementInterface(classId, implementInterfaceArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Class with ID {classId} not found.");
        _classRepositoryMock.Verify(x => x.GetById(classId), Times.Once);
    }

    [TestMethod]
    public void ImplementInterface_ShouldThrowException_WhenInterfaceDoesNotExist()
    {
        // Arrange
        var classId = _testClass.Id;
        var implementInterfaceArgs = new ImplementInterfaceArgs("NonExistentInterface", []);

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns(_testClass);

        _interfaceRepositoryMock.Setup(x => x.GetByName(implementInterfaceArgs.InterfaceName))
            .Returns((Interface?)null);

        // Act
        var act = () => _classService.ImplementInterface(classId, implementInterfaceArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Interface {implementInterfaceArgs.InterfaceName} not found.");
        _classRepositoryMock.Verify(x => x.GetById(classId), Times.Once);
        _interfaceRepositoryMock.Verify(x => x.GetByName(implementInterfaceArgs.InterfaceName), Times.Once);
    }

    [TestMethod]
    public void RemoveInterfaceImplementation_WhenClassDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var classId = 999;
        var interfaceId = 1;

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns((Class?)null);

        // Act
        var act = () => _classService.RemoveInterfaceImplementation(classId, interfaceId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Class with ID {classId} not found.");
        _classRepositoryMock.Verify(x => x.GetById(classId), Times.Once);
    }

    [TestMethod]
    public void RemoveInterfaceImplementation_WhenInterfaceDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var classId = _testClass.Id;
        var interfaceId = 999;

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns(_testClass);

        _interfaceRepositoryMock.Setup(x => x.GetById(interfaceId)).Returns((Interface?)null);

        // Act
        var act = () => _classService.RemoveInterfaceImplementation(classId, interfaceId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Interface with ID {interfaceId} not found.");
        _classRepositoryMock.Verify(x => x.GetById(classId), Times.Once);
        _interfaceRepositoryMock.Verify(x => x.GetById(interfaceId), Times.Once);
    }

    [TestMethod]
    public void RemoveInterfaceImplementation_WhenClassIsBeingUsed_ShouldThrowException()
    {
        // Arrange
        var classId = _testClass.Id;
        var interfaceId = 1;
        var @interface = new Interface("IExampleInterface", _testNamespace);
        _testClass.Interfaces.Add(@interface);

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns(_testClass)
            .Verifiable();

        _interfaceRepositoryMock.Setup(x => x.GetById(interfaceId))
            .Returns(@interface).Verifiable();

        _classRepositoryMock.Setup(x => x.IsBeingUsed(classId)).Returns(true)
            .Verifiable();

        // Act
        var act = () => _classService.RemoveInterfaceImplementation(classId, interfaceId);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage(
                $"Cannot remove interface implementation from class '{_testClass.Name}' because it is being used.");
        _classRepositoryMock.VerifyAll();
        _interfaceRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void RemoveInterfaceImplementation_WhenConditionsAreMet_ShouldRemoveInterfaceImplementation()
    {
        // Arrange
        var classId = _testClass.Id;
        var interfaceId = 1;
        var @interface = new Interface("IExampleInterface", _testNamespace) { Id = interfaceId };
        _testClass.Interfaces.Add(@interface);

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns(_testClass)
            .Verifiable();

        _interfaceRepositoryMock.Setup(x => x.GetById(interfaceId))
            .Returns(@interface).Verifiable();

        _classRepositoryMock.Setup(x => x.IsBeingUsed(classId)).Returns(false)
            .Verifiable();

        _classRepositoryMock.Setup(x => x.Update(_testClass))
            .Verifiable();

        // Act
        _classService.RemoveInterfaceImplementation(classId, interfaceId);

        // Assert
        _testClass.Interfaces.Should().NotContain(@interface);
        _classRepositoryMock.VerifyAll();
        _interfaceRepositoryMock.VerifyAll();
    }
}
