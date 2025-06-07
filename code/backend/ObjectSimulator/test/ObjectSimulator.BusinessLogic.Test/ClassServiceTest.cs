using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;
using InnerMethodLinkDto = ObjectSimulator.Domain.Dtos.ClassServiceDTOs.InnerMethodLinkDto;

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

    private Class _testClass = null!;
    private Method _testMethod = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>();
        _classBuilderMock = new Mock<IClassBuilder>();
        _accessTypeRepositoryMock = new Mock<IAccessTypeRepository>();
        _methodRepositoryMock = new Mock<IMethodRepository>();
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>();
        _interfaceRepositoryMock = new Mock<IInterfaceRepository>(MockBehavior.Strict);
        _methodFactoryMock = new Mock<IMethodFactory>(MockBehavior.Strict);
        _methodConstructionHelperMock = new Mock<IMethodConstructionHelper>(MockBehavior.Strict);
        _classService = new ClassService(_classRepositoryMock.Object, _classBuilderMock.Object,
            _accessTypeRepositoryMock.Object, _methodRepositoryMock.Object, _simulatedTypeRepositoryMock.Object,
            _interfaceRepositoryMock.Object,
            _methodFactoryMock.Object, _methodConstructionHelperMock.Object);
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


    #region CreateClass

    [TestMethod]
    public void CreateClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var classData = new ClassDataDto("Clase");
        var attributes = new List<ClassAttributeDto> { new ClassAttributeDto("atributo", "string", "string", 0) };
        var methods = new List<ClassMethodDto> { new ClassMethodDto("metodo", "string", 0, false, false, [], [], []) };

        // Act

        // Assert
        _classBuilderMock.Setup(x =>
            x.SetInitialValues(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<Class?>()));
        _classBuilderMock.Setup(x => x.AddAttribute(It.IsAny<string>(), It.IsAny<SimulatedType>(),
            It.IsAny<SimulatedType>(), It.IsAny<Access>()));
        _classBuilderMock.Setup(x => x.AddMethod(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(),
            It.IsAny<SimulatedType>(), It.IsAny<Access>(), It.IsAny<List<Parameter>>(), It.IsAny<List<LocalVariable>>(),
            It.IsAny<List<InnerMethodLink>>()));
        _classBuilderMock.Setup(x => x.Reset());
        _classBuilderMock.Setup(x => x.GetClass()).Returns(new Class(
            classData.Name!,
            classData.IsAbstract,
            classData.IsSealed,
            null
        ));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(It.IsAny<int>())).Returns(new Access("Public"));

        Class retorno = _classService.CreateClass(classData, attributes, methods);


        retorno.Name.Should().BeSameAs(classData.Name);
    }

    [TestMethod]
    public void CreateClass_ShouldThrowExceptionIfClassAlreadyExists()
    {
        // Arrange
        var classData = new ClassDataDto("Clase");

        // Assert
        _classRepositoryMock.Setup(x => x.GetByName(classData.Name!)).Returns(new Class(classData.Name!));

        // Act
        Action act = () => _classService.CreateClass(classData, [], []);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Class already exists, use other name.");
    }

    [TestMethod]
    public void CreateClass_ShouldThrowExceptionIfAMethodIsUnreachable()
    {
        // Arrange
        var classData = new ClassDataDto("Clase");
        var attributes = new List<ClassAttributeDto> { new ClassAttributeDto("atributo", "string", "string", 0) };
        var innerMethods = new List<InnerMethodLinkDto> { new InnerMethodLinkDto("param", 0) };
        var testClass = new Class("TestClass", false, false, null);
        var methods = new List<ClassMethodDto>
        {
            new ClassMethodDto("metodo", "string", 0, false, false, [], [], innerMethods)
        };
        var method = new CompositeMethod(
            name: "metodo",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: testClass,
            returnSimulatedType: new SimulatedType("string"),
            accessType: new Access("public"),
            parameters: null,
            localVariables: null,
            innerMethods: null
        );
        testClass.AddMethod(method);

        // Act
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(It.IsAny<int>())).Returns(new Access("public"));
        _classRepositoryMock.Setup(x => x.GetByName("string")).Returns(new Class("string", false, false, null));
        _classRepositoryMock.Setup(x => x.GetByName("TestClass")).Returns(testClass);
        _methodRepositoryMock.Setup(x => x.GetById(0)).Returns(method);
        _classBuilderMock.Setup(x => x.GetClass()).Returns(new Class(
            classData.Name!,
            classData.IsAbstract,
            classData.IsSealed,
            null
        ));
        Action act = () => _classService.CreateClass(classData, attributes, methods);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("A inner method is unreachable.");
    }

    #endregion

    #region DeleteClass

    [TestMethod]
    public void DeleteClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var className = "Clase";
        var Class = new Class(className) { Id = 1, IsAbstract = false, IsSealed = false, BaseClass = null };

        _classRepositoryMock.Setup(x => x.Delete(It.IsAny<Class>()));
        _classRepositoryMock.Setup(x => x.GetById(Class.Id)).Returns(Class);

        // Act
        _classService.DeleteClass(Class.Id);

        // Assert
        _classRepositoryMock.Verify(x => x.Delete(It.IsAny<Class>()), Times.Once);
    }

    [TestMethod]
    public void DeleteClass_ShouldThrowException_WhenClassIsBeingUsed()
    {
        // Arrange
        var className = "Clase";
        var Class = new Class(className)
        {
            Id = 1,
            Name = className,
            IsAbstract = false,
            IsSealed = false,
            BaseClass = null
        };

        _classRepositoryMock.Setup(x => x.GetById(Class.Id)).Returns(Class);
        _classRepositoryMock.Setup(x => x.IsBeingUsed(Class.Id)).Returns(true);

        // Act
        Action act = () => _classService.DeleteClass(Class.Id);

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
        var Class = new Class("Clase") { Id = 1, IsAbstract = false, IsSealed = false, BaseClass = null };
        var classData = new ClassDataDto("Clase2", false, false);
        _classRepositoryMock.Setup(x => x.GetById(Class.Id)).Returns(Class);
        _classRepositoryMock.Setup(x => x.Update(It.IsAny<Class>())).Verifiable();
        _classService.ModifyClass(Class.Id, classData);

        _classRepositoryMock.Verify(x => x.Update(It.IsAny<Class>()), Times.Once);
    }


    [TestMethod]
    public void ModifyClass_ThrowsException_IfClassIsFatherAndAffectsChildrens()
    {
        // Arrange
        var Class = new Class("Clase") { Id = 1, IsAbstract = false, IsSealed = false, BaseClass = null };
        var Class2 = new Class("Clase2") { Id = 2, IsAbstract = false, IsSealed = false, BaseClass = Class };
        var classData = new ClassDataDto("Clase2", false, false);
        _classRepositoryMock.Setup(x => x.GetById(Class.Id)).Returns(Class);
        _classRepositoryMock.Setup(x => x.Update(It.IsAny<Class>())).Verifiable();
        _classRepositoryMock.Setup(x => x.IsBeingUsed(Class.Id)).Returns(true);

        // Act
        Action act = () => _classService.ModifyClass(Class.Id, classData);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Cannot modify a class that is being use by other class.");
    }

    [TestMethod]
    public void ModifyClass_ThrowsException_IfClassDoesNotExist()
    {
        // Arrange
        var classId = 999;
        var classData = new ClassDataDto("Clase2", false, false);
        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns((Class?)null);

        // Act
        Action act = () => _classService.ModifyClass(classId, classData);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Class not found.");
    }

    #endregion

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
        _testMethod.AddLocalVariable(new LocalVariable("localVar", new SimulatedType("int"), new SimulatedType("int")));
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
            isSealed: false,
            declaringSimulatedType: _testClass,
            returnSimulatedType: new SimulatedType("void"),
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

        var referenceClass = new Class("ReferenceClass", false, false, null);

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

        var referenceClass = new Class("ReferenceClass", false, false, null);
        var objectClass = new Class("ObjectClass", false, false, null);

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

        var referenceClass = new Class("ReferenceClass", false, false, null);
        var objectClass = new Class("ObjectClass", false, false, referenceClass);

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

        var referenceClass = new Class("ReferenceClass", false, false, null);
        var objectClass = new Class("ObjectClass", false, false, referenceClass);
        var method = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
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

        var referenceClass = new Class("ReferenceClass", false, false, null);
        var objectClass = new Class("ObjectClass", false, false, referenceClass);
        var method = new CompositeMethod(
            name: "Method",
            isAbstract: false,
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: new SimulatedType("void"),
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

        var referenceCall = referenceClass.Name + ".";
        var expectedString = $"{referenceCall}{method.Execute()}";

        // Act
        var result = _classService.ExecuteMethod(referenceId, executeMethodDto);

        // Assert
        result.Should().NotBeNull();
        result.Result.Should().Be(expectedString);
        _classRepositoryMock.VerifyAll();
        _methodRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ImplementInterface_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var classId = _testClass.Id;
        var interfaceName = "IExampleInterface";
        var referenceType = new SimulatedType("string");

        var parameterArgs = new AddParameterArgs("param1", referenceType.Name);
        var localVariableArgs = new AddLocalVariableArgs("localVar", referenceType.Name, referenceType.Name);
        var innerMethodCallArgs = new AddInnerMethodCallArgs(_testMethod.Id, "this");

        var methodArgs = new AddMethodArgs(
            methodName: "Method1",
            isAbstract: false,
            isSealed: false,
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
            isSealed: false,
            declaringSimulatedType: null,
            returnSimulatedType: referenceType,
            accessType: new Access("public"),
            parameters: [parameter]
        );

        var @interface = new Interface(
            name: interfaceName
        );
        @interface.AddMethod(interfaceMethod);

        var methodToImplement = new CompositeMethod(
            name: methodArgs.MethodName,
            isAbstract: false,
            isSealed: false,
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

        _methodFactoryMock.Setup(x => x.CreateMethod(methodArgs))
            .Returns(methodToImplement).Verifiable();

        _methodConstructionHelperMock.Setup(x =>
                x.AddInnerMethodCalls(_testClass, methodToImplement, methodArgs.InnerMethodCalls))
            .Verifiable();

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

        _interfaceRepositoryMock.Setup(x => x.GetByName(implementInterfaceArgs.InterfaceName)).Returns((Interface?)null);

        // Act
        var act = () => _classService.ImplementInterface(classId, implementInterfaceArgs);

        // Assert
        act.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Interface {implementInterfaceArgs.InterfaceName} not found.");
        _classRepositoryMock.Verify(x => x.GetById(classId), Times.Once);
        _interfaceRepositoryMock.Verify(x => x.GetByName(implementInterfaceArgs.InterfaceName), Times.Once);
    }
}
