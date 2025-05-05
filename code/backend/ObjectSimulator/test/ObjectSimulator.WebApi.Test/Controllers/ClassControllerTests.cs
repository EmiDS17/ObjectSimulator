using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.WebApi.Controllers;

namespace ObjectSimulator.WebApi.Test.Controllers;

[TestClass()]
public class ClassControllerTests
{
    private Mock<IClassService>? _serviceMock;
    private ClassController? _controller;
    private Class? _classInstance;
    private ClassDto? _classDto;

    [TestInitialize]
    public void SetUp()
    {
        _serviceMock = new Mock<IClassService>(MockBehavior.Strict);
        _controller = new ClassController(_serviceMock.Object);
        _classInstance = new Class
        {
            Id = 1,
            Name = "TestClass1",
            Attributes = [
                new() { Id = 1, Name = "Attribute1", SimulatedType = new SimulatedType("int") { Id = 1 } },
                new() { Id = 2, Name = "Attribute2", SimulatedType = new SimulatedType("string") { Id = 2 } }
            ],
            Methods = [
                new CompositeMethod() { Id = 1, Name = "Method1", ReturnType = new SimulatedType("void") { Id = 3 } },
                new CompositeMethod() { Id = 2, Name = "Method2", ReturnType = new SimulatedType("int") { Id = 1 } }
            ]
        };
        _classDto = new ClassDto(
            1,
            "TestClass1",
            false,
            false,
            null,
            [
                new(1, AccessDto.Public, "Attribute1", new SimulatedTypeDto(1, "int")),
                new(2, AccessDto.Public, "Attribute2", new SimulatedTypeDto(2, "string"))
            ],
            [
                new MethodDto(1, "Method1", false, false, new(3, "void"), AccessDto.Public,
                    [
                        new ParameterDto(1, "param1", new(2, "string")),
                        new ParameterDto(2, "param2", new(3, "paramType3"))
                    ],
                    [
                        new LocalVariableDto(1, "localVar1", new(1, "int")),
                        new LocalVariableDto(2, "localVar2", new(4, "localVarType1"))
                    ],
                    [
                        new Domain.Dtos.InnerMethodLinkDto(1, "source1", "innerMethod1"),
                        new Domain.Dtos.InnerMethodLinkDto (2, "source2", "innerMethod2")
                    ]
                ),
                new MethodDto(2, "Method2", false, false, new(1, "int"), AccessDto.Public,
                    [
                        new ParameterDto(1, "param1", new(2, "string")),
                        new ParameterDto(3, "param3", new(4, "paramType4"))
                    ],
                    [
                        new LocalVariableDto(1, "localVar1", new(1, "int")),
                        new LocalVariableDto(3, "localVar3", new(4, "localVarType3"))
                    ],
                    [
                        new Domain.Dtos.InnerMethodLinkDto(1, "source1", "innerMethod1"),
                        new Domain.Dtos.InnerMethodLinkDto (3, "source3", "innerMethod3")
                    ]
                )
            ]);
    }

    [TestMethod()]
    public void CreateTest_Ok_ReturnsCreatedClass()
    {
        // Arrange
        _serviceMock!.Setup(x => x.CreateClass(It.IsAny<ClassDto>()))
            .Returns(_classDto!);

        // Act
        var result = _controller!.Create(_classDto!) as CreatedAtActionResult;

        // Assert
        var classDto = result.Value as ClassDto;
        classDto.Should().BeEquivalentTo<ClassDto>(_classDto!);
        _serviceMock.Verify(x => x.CreateClass(It.IsAny<ClassDto>()), Times.Once);
    }
}
