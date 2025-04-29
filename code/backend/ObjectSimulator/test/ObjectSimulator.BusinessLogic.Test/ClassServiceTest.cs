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

    [TestInitialize]
    public void Setup()
    {
        _classRepositoryMock = new Mock<IClassRepository>();
        _classBuilderMock = new Mock<IClassBuilder>();
        _classService = new ClassService(_classRepositoryMock.Object, _classBuilderMock.Object);
    }


    #region CreateClass


    [TestMethod]
    public void CreateClass_ShouldWork_WithCorrectCall()
    {
        // Arrange
        var classData = new ClassDataDto("Clase");
        var attributes = new List<ClassAttributeDto>
        {
            new ClassAttributeDto("atributo", "string", 0),
        };
        var methods = new List<ClassMethodDto>
        {
            new ClassMethodDto("metodo","string" ,0,false,false,[],[],[])
        };
        
        // Act
        Class retorno = _classService.CreateClass(classData, attributes, methods);

        // Assert
        _classRepositoryMock.Verify(x => x.Add(It.IsAny<Class>()), Times.Once);
        _classBuilderMock.Verify(x=>x.setInitialValues(classData.Name!,false,false,null), Times.Once);
        _classBuilderMock.Verify(x => x.addAttribute(It.IsAny<string>(), It.IsAny<SimulatedType>(), It.IsAny<Access>()), Times.Exactly(attributes.Count));
        _classBuilderMock.Verify(x => x.addMethod(It.IsAny<string>(),false,false, It.IsAny<SimulatedType>(), It.IsAny<Access>(), It.IsAny<List<Parameter>>(), It.IsAny<List<LocalVariable>>(), It.IsAny<List<InnerMethodLink>>()), Times.Exactly(methods.Count));
        _classBuilderMock.Setup(x => x.getClass()).Returns(new Class( 
            classData.Name!,
            classData.IsAbstract,
            classData.IsSealed,
            null
        ));
        _classBuilderMock.Verify(x => x.reset(), Times.Once);

        retorno.Name.Should().Equals(classData.Name);
    }
    

    #endregion
}
