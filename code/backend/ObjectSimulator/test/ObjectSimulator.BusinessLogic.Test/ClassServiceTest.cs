using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.BusinessLogic.Abstractions.DTOS;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ClassServiceTest
{
    private Mock<IClassRepository> _classRepositoryMock = null!;
    private Mock<IClassBuilder> _classBuilderMock = null!;
    private ClassService _classService = null!;
    private Mock<IAccessTypeRepository> _accessTypeRepositoryMock = null!;
    private Mock<IMethodRepository> _methodRepositoryMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>();
        _classBuilderMock = new Mock<IClassBuilder>();
        _accessTypeRepositoryMock = new Mock<IAccessTypeRepository>();
        _methodRepositoryMock = new Mock<IMethodRepository>();
        _classService = new ClassService(_classRepositoryMock.Object, _classBuilderMock.Object,
            _accessTypeRepositoryMock.Object, _methodRepositoryMock.Object);
    }


    #region CreateClass

    [TestMethod]
    public void CreateClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var classData = new ClassDataDto("Clase");
        var attributes = new List<ClassAttributeDto> { new ClassAttributeDto("atributo", "string", 0), };
        var methods = new List<ClassMethodDto> { new ClassMethodDto("metodo", "string", 0, false, false, [], [], []) };

        // Act

        // Assert
        _classBuilderMock.Setup(x =>
            x.setInitialValues(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<Class?>()));
        _classBuilderMock.Setup(x => x.addAttribute(It.IsAny<string>(), It.IsAny<SimulatedType>(), It.IsAny<Access>()));
        _classBuilderMock.Setup(x => x.addMethod(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>(),
            It.IsAny<SimulatedType>(), It.IsAny<Access>(), It.IsAny<List<Parameter>>(), It.IsAny<List<LocalVariable>>(),
            It.IsAny<List<InnerMethodLink>>()));
        _classBuilderMock.Setup(x => x.reset());
        _classBuilderMock.Setup(x => x.getClass()).Returns(new Class(
            classData.Name!,
            classData.IsAbstract,
            classData.IsSealed,
            null
        ));
        _accessTypeRepositoryMock.Setup(x => x.GetAccessType(It.IsAny<int>())).Returns(new Access("Public"));

        Class retorno = _classService.CreateClass(classData, attributes, methods);


        retorno.Name.Should().BeSameAs(classData.Name);
    }

    #endregion

    #region DeleteClass

    [TestMethod]
    public void DeleteClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var className = "Clase";
        var Class = new Class
        {
            Id = 1,
            Name = className,
            IsAbstract = false,
            IsSealed = false,
            BaseClass = null
        };
        

        // Act

        // Assert
        _classRepositoryMock.Setup(x => x.Delete(It.IsAny<int>()));
        _classRepositoryMock.Setup(x => x.GetByName("Clase")).Returns(Class);
        _classService.DeleteClass(className);
        _classRepositoryMock.Verify(x => x.Delete(It.IsAny<int>()), Times.Once);
    }
    
    [TestMethod]
    
    public void DeleteClass_ShouldThrowException_WhenClassIsBeingUsed()
    {
        // Arrange
        var className = "Clase";
        var Class = new Class
        {
            Id = 1,
            Name = className,
            IsAbstract = false,
            IsSealed = false,
            BaseClass = null
        };
        
        _classRepositoryMock.Setup(x => x.GetByName("Clase")).Returns(Class);
        _classRepositoryMock.Setup(x => x.IsBeingUsed("Clase")).Returns(true);
        
        // Act
        Action act = () => _classService.DeleteClass(className);

        // Assert
        act.Should().Throw<Exception>().WithMessage("Cannot delete a class that is being used by other class.");
    }
    
    [TestMethod]
    
    public void DeleteClass_ShouldThrowException_WhenClassDoesNotExist()
    {
        // Arrange
        var className = "Clase";
        _classRepositoryMock.Setup(x => x.GetByName("Clase")).Returns((Class?)null);
        
        // Act
        Action act = () => _classService.DeleteClass(className);

        // Assert
        act.Should().Throw<NullReferenceException>().WithMessage("Class not found.");
    }

    #endregion

    #region ModifyClass

    [TestMethod]
    public void ModifyClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var Class = new Class
        {
            Id = 1,
            Name = "Clase",
            IsAbstract = false,
            IsSealed = false,
            BaseClass = null
        };
        var classData = new ClassDataDto("Clase2", false, false, null);
        _classRepositoryMock.Setup(x => x.GetByName("Clase")).Returns(Class);
        _classRepositoryMock.Setup(x => x.Update(It.IsAny<Class>())).Verifiable();
        _classService.ModifyClass("Clase", classData);

        _classRepositoryMock.Verify(x => x.Update(It.IsAny<Class>()), Times.Once);
        

    }
    
    
    [TestMethod]
    public void ModifyClass_ThrowsException_IfClassIsFatherAndAffectsChildrens()
    {
        // Arrange
        var Class = new Class
        {
            Id = 1,
            Name = "Clase",
            IsAbstract = false,
            IsSealed = false,
            BaseClass = null
        };
        var Class2 = new Class
        {
            Id = 2,
            Name = "Clase2",
            IsAbstract = false,
            IsSealed = false,
            BaseClass = Class
        };
        var classData = new ClassDataDto("Clase2", false, false, null);
        _classRepositoryMock.Setup(x => x.GetByName("Clase")).Returns(Class);
        _classRepositoryMock.Setup(x => x.Update(It.IsAny<Class>())).Verifiable();
        _classRepositoryMock.Setup(x => x.IsBeingUsed("Clase")).Returns(true);
        
        // Act
        Action act = () => _classService.ModifyClass("Clase", classData);

        // Assert
        act.Should().Throw<Exception>().WithMessage("Cannot modify a class that is being use by other class.");
        
    }
    
    [TestMethod]
    
    public void ModifyClass_ThrowsException_IfClassDoesNotExist()
    {
        // Arrange
        var classData = new ClassDataDto("Clase2", false, false, null);
        _classRepositoryMock.Setup(x => x.GetByName("Clase")).Returns((Class?)null);
        
        // Act
        Action act = () => _classService.ModifyClass("Clase", classData);

        // Assert
        act.Should().Throw<NullReferenceException>().WithMessage("Class not found.");
        
    }
    
    
    #endregion
    
}
