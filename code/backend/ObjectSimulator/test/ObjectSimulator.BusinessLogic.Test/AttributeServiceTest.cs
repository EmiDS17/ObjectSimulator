using FluentAssertions;
using Moq;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class AttributeServiceTest
{
    private Mock<IAttributeRepository> _attributeRepositoryMock = null!;
    private Mock<IClassRepository> _classRepositoryMock = null!;
    private Mock<IAccessTypeRepository> _accessTypeRepositoryMock = null!;
    private Mock<ISimulatedTypeRepository> _simulatedTypeRepositoryMock = null!;
    private AttributeService _attributeService = null!;

    private Namespace _namespace = null!;

    [TestInitialize]
    public void Setup()
    {
        _attributeRepositoryMock = new Mock<IAttributeRepository>();
        _classRepositoryMock = new Mock<IClassRepository>();
        _accessTypeRepositoryMock = new Mock<IAccessTypeRepository>();
        _simulatedTypeRepositoryMock = new Mock<ISimulatedTypeRepository>();
        _attributeService = new AttributeService(_attributeRepositoryMock.Object, _classRepositoryMock.Object,
            _accessTypeRepositoryMock.Object, _simulatedTypeRepositoryMock.Object);

        _namespace = new Namespace("TestNamespace");
    }

    #region CreateAttribute

    [TestMethod]
    public void CreateAttribute_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var className = "Clase";
        var attribute = new AddAttributeArgs("atributo", true, "string", "string", 0);
        var clase = new Class(className, false, false, null, _namespace);

        _classRepositoryMock.Setup(x => x.GetById(clase.Id)).Returns(clase);
        _classRepositoryMock.Setup(x => x.Update(clase));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string"))
            .Returns(new Class("string", false, false, null, _namespace));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(It.IsAny<int>())).Returns(new Access("Public"));

        // Act
        _attributeService.CreateAttribute(clase.Id, attribute);

        // Assert
        _attributeRepositoryMock.Verify(x => x.Add(It.IsAny<SimulatedAttribute>()), Times.Once);
        clase.Attributes[0].Name.Should().Be("atributo");
        clase.Attributes[0].IsStatic.Should().BeTrue();
        clase.Attributes[0].ReferenceType.Name.Should().Be("string");
        clase.Attributes[0].AccessType.Name.Should().Be("Public");
    }


    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenClassNotFound()
    {
        // Arrange
        var classId = 999;
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);

        _classRepositoryMock.Setup(x => x.GetById(classId)).Returns((Class?)null);

        // Act
        Action act = () => _attributeService.CreateAttribute(classId, attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Class not found.");
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenAccessTypeNotFound()
    {
        // Arrange
        var className = "Clase";
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);
        var clase = new Class(className, false, false, null, _namespace);

        _classRepositoryMock.Setup(x => x.GetById(clase.Id)).Returns(clase);
        _classRepositoryMock.Setup(x => x.Update(clase));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string"))
            .Returns(new Class("string", false, false, null, _namespace));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(It.IsAny<int>())).Returns((Access?)null);

        // Act
        Action act = () => _attributeService.CreateAttribute(clase.Id, attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Access type not found.");
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenAttributeNameEmpty()
    {
        // Arrange
        var className = "Clase";
        var attribute = new AddAttributeArgs("", false, "string", "string", 0);
        var clase = new Class(className, false, false, null, _namespace);

        _classRepositoryMock.Setup(x => x.GetById(clase.Id)).Returns(clase);
        _classRepositoryMock.Setup(x => x.Update(clase));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string"))
            .Returns(new Class("string", false, false, null, _namespace));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(It.IsAny<int>())).Returns(new Access("Public"));

        // Act
        Action act = () => _attributeService.CreateAttribute(clase.Id, attribute);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Attribute name cannot be null or empty.");
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenAttributeClassNotFound()
    {
        // Arrange
        var className = "Clase";
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);
        var clase = new Class(className, false, false, null, _namespace);

        _classRepositoryMock.Setup(x => x.GetById(clase.Id)).Returns(clase);
        _classRepositoryMock.Setup(x => x.Update(clase));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string")).Returns((Class?)null);
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(It.IsAny<int>())).Returns(new Access("Public"));

        // Act
        Action act = () => _attributeService.CreateAttribute(clase.Id, attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Attribute type not found.");
    }

    [TestMethod]
    public void CreateAttribute_ShouldThrowException_WhenInstanceTypeNotFound()
    {
        // Arrange
        var className = "Clase";
        var attribute = new AddAttributeArgs("atributo", false, "string", "int", 0);
        var clase = new Class(className, false, false, null, _namespace);

        _classRepositoryMock.Setup(x => x.GetById(clase.Id)).Returns(clase);
        _classRepositoryMock.Setup(x => x.Update(clase));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string"))
            .Returns(new Class("string", false, false, null, _namespace));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("int")).Returns((Class?)null);
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(It.IsAny<int>())).Returns(new Access("Public"));

        // Act
        Action act = () => _attributeService.CreateAttribute(clase.Id, attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Instance type not found.");
    }

    #endregion

    #region DeleteAttribute

    [TestMethod]
    public void DeleteAttribute_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var attributeId = 1;
        var type = new Class("string", false, false, null, _namespace);
        var attribute =
            new SimulatedAttribute("atributo", false, new Access("Public"), type, type);

        _attributeRepositoryMock.Setup(x => x.GetById(attributeId)).Returns(attribute);
        _classRepositoryMock.Setup(x => x.GetByAttributeId(attributeId))
            .Returns(new Class("string", false, false, null, _namespace));
        _attributeRepositoryMock.Setup(x => x.Delete(attribute));

        // Act
        _attributeService.DeleteAttribute(attributeId);

        // Assert
        _attributeRepositoryMock.Verify(x => x.Delete(attribute), Times.Once);
    }

    [TestMethod]
    public void DeleteAttribute_ShouldThrowException_WhenAttributeNotFound()
    {
        // Arrange
        var attributeId = 1;

        _attributeRepositoryMock.Setup(x => x.GetById(attributeId)).Returns((SimulatedAttribute?)null);

        // Act
        Action act = () => _attributeService.DeleteAttribute(attributeId);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Attribute not found.");
    }

    [TestMethod]
    public void DeleteAttribute_ShouldThrowException_WhenAttributeIsBeingUsed()
    {
        // Arrange
        var attributeId = 1;
        var type = new SimulatedType("string", _namespace);
        var attribute = new SimulatedAttribute("atributo", false, new Access("Public"), type, type);
        var classEntity = new Class("Clase", false, false, null, _namespace);

        classEntity.Attributes.Add(attribute);

        _attributeRepositoryMock.Setup(x => x.GetById(attributeId)).Returns(attribute).Verifiable();
        _classRepositoryMock.Setup(x => x.GetByAttributeId(attributeId)).Returns(classEntity).Verifiable();
        _attributeRepositoryMock.Setup(x => x.IsBeingUsed(classEntity.Id, attribute.Name)).Returns(true).Verifiable();

        // Act
        Action act = () => _attributeService.DeleteAttribute(attributeId);

        // Assert
        act.Should().Throw<BusinessException>().WithMessage("Cannot delete an attribute if it is being used.");
        _attributeRepositoryMock.VerifyAll();
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void DeleteAttribute_ShouldThrowException_WhenClassIsBeingUsed()
    {
        // Arrange
        var attributeId = 1;
        var type = new SimulatedType("string", _namespace);
        var classEntity = new Class("Clase", false, false, null, _namespace);
        var attribute = new SimulatedAttribute("atributo", false, new Access("Public"), type, type);
        classEntity.Attributes.Add(attribute);
        _ = new Class("ClaseDos", false, false, classEntity, _namespace);

        _attributeRepositoryMock.Setup(x => x.GetById(attributeId)).Returns(attribute);
        _classRepositoryMock.Setup(x => x.GetByAttributeId(attributeId)).Returns(classEntity);
        _classRepositoryMock.Setup(x => x.IsBeingUsed(classEntity.Id)).Returns(true);


        // Act
        Action act = () => _attributeService.DeleteAttribute(attributeId);

        // Assert
        act.Should().Throw<BusinessException>().WithMessage("Cannot delete an attribute if its class is being used.");
    }

    #endregion

    #region ModifyAttribute

    [TestMethod]
    public void ModifyAttribute_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("atributo", true, "string", "string", 0);
        var classEntity = new Class("Clase", false, false, null, _namespace);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);
        classEntity.Attributes.Add(attributeEntity);

        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity);
        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id)).Returns(classEntity);
        _classRepositoryMock.Setup(x => x.IsBeingUsed(classEntity.Id)).Returns(false);
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string"))
            .Returns(new Class("string", false, false, null, _namespace));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(classEntity.Name))
            .Returns(new Class("string", false, false, null, _namespace));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(attribute.AccessType)).Returns(new Access("Public"));
        _attributeRepositoryMock.Setup(x => x.Update(attributeEntity));

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().NotThrow();
        attributeEntity.Name.Should().Be("atributo");
        attributeEntity.IsStatic.Should().BeTrue();
    }


    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenAttributeNotFound()
    {
        // Arrange
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);

        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns((SimulatedAttribute?)null);

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Attribute not found.");
    }

    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenAttributeIsBeingUsed()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);
        var classEntity = new Class("Clase", false, false, null, _namespace);
        classEntity.Attributes.Add(attributeEntity);

        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity).Verifiable();
        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id)).Returns(classEntity).Verifiable();
        _attributeRepositoryMock.Setup(x => x.IsBeingUsed(classEntity.Id, attributeEntity.Name)).Returns(true)
            .Verifiable();

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<BusinessException>().WithMessage("Cannot modify an attribute if it is being used.");
        _attributeRepositoryMock.VerifyAll();
        _classRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenClassIsBeingUsed()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);
        var classEntity = new Class("Clase", false, false, null, _namespace);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);
        classEntity.Attributes.Add(attributeEntity);
        _ = new Class("ClaseDos", false, false, classEntity, _namespace);

        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity);
        _classRepositoryMock.Setup(x => x.GetByName(classEntity.Name))
            .Returns(new Class("string", false, false, null, _namespace));
        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id)).Returns(classEntity);
        _classRepositoryMock.Setup(x => x.IsBeingUsed(classEntity.Id)).Returns(true);

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<BusinessException>().WithMessage("Cannot modify an attribute if its class is being used.");
    }

    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenClassNotFound()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);

        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id))
            .Returns(new Class("string", false, false, null, _namespace));
        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity);
        _classRepositoryMock.Setup(x => x.GetByName("string")).Returns((Class?)null);

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Attribute type not found.");
    }

    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenInstanceTypeNotFound()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("atributo", false, "string", "int", 0);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);

        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity);
        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id))
            .Returns(new Class("string", false, false, null, _namespace));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(attribute.ReferenceType))
            .Returns(new Class("string", false, false, null, _namespace));
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(attribute.InstanceType)).Returns((Class?)null);
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(attribute.AccessType)).Returns(new Access("Public"));

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Instance type not found.");
    }

    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenAccessTypeNotFound()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("atributo", false, "string", "string", 0);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);

        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id))
            .Returns(new Class("string", false, false, null, _namespace));
        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity);
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string"))
            .Returns(new Class("string", false, false, null, _namespace));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(attribute.AccessType)).Returns((Access?)null);

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Access type not found.");
    }


    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenAttributeNameEmpty()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("", false, "string", "string", 0);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);

        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id))
            .Returns(new Class("string", false, false, null, _namespace));
        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity);
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string"))
            .Returns(new Class("string", false, false, null, _namespace));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(attribute.AccessType)).Returns(new Access("Public"));

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("Attribute name cannot be null or empty.");
    }

    [TestMethod]
    public void ModifyAttribute_ShouldThrowException_WhenReferenceTypeNotFound()
    {
        // Arrange
        var type = new SimulatedType("string", _namespace);
        var attribute = new AddAttributeArgs("atributo", false, "int", "string", 0);
        var attributeEntity = new SimulatedAttribute("oldatributo", false, new Access("Public"), type, type);

        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id))
            .Returns(new Class("string", false, false, null, _namespace));
        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity);
        _simulatedTypeRepositoryMock.Setup(x => x.GetByName(attribute.ReferenceType)).Returns((Class?)null);
        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(attribute.AccessType)).Returns(new Access("Public"));

        // Act
        Action act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<ResourceNotFoundException>().WithMessage("Attribute type not found.");
    }

    [TestMethod]
    public void ModifyAttribute_ShouldCheckIfResultingTypesAreInstantiable()
    {
        // Arrange
        var referenceType = new SimulatedType("string", _namespace);
        var newInstanceType = new SimulatedType("int", _namespace);
        var attribute = new AddAttributeArgs("atributo", false, "string", "int", 0);
        var attributeEntity =
            new SimulatedAttribute("oldatributo", false, new Access("Public"), referenceType, referenceType);

        _classRepositoryMock.Setup(x => x.GetByAttributeId(attribute.Id))
            .Returns(new Class("string", false, false, null, _namespace))
            .Verifiable();

        _attributeRepositoryMock.Setup(x => x.GetById(attribute.Id)).Returns(attributeEntity)
            .Verifiable();

        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("string")).Returns(referenceType)
            .Verifiable();

        _simulatedTypeRepositoryMock.Setup(x => x.GetByName("int")).Returns(newInstanceType)
            .Verifiable();

        _accessTypeRepositoryMock.Setup(x => x.GetAccessById(attribute.AccessType)).Returns(new Access("public"))
            .Verifiable();

        // Act
        var act = () => _attributeService.ModifyAttribute(attribute);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage(
                $"The instance type '{newInstanceType.Name}' cannot be instantiated by the reference type '{referenceType.Name}'.");
        _classRepositoryMock.VerifyAll();
        _attributeRepositoryMock.VerifyAll();
        _simulatedTypeRepositoryMock.VerifyAll();
        _accessTypeRepositoryMock.VerifyAll();
    }

    #endregion
}
