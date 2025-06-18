using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.WebApi.Test.TestData;

public static class ClassTestData
{
    public static Class GetClass() => new("TestClass1", false, false, null, new Namespace("TestNamespace"))
    {
        Id = 1,
        Attributes = [
                new() { Id = 1, Name = "Attribute1", ReferenceType = new SimulatedType("int", new Namespace("TestNamespace")) { Id = 1 } },
            new() { Id = 2, Name = "Attribute2", ReferenceType = new SimulatedType("string", new Namespace("TestNamespace")) { Id = 2 } }
            ],
        Methods = [
                new CompositeMethod() { Id = 1, Name = "Method1", ReturnType = new SimulatedType("void", new Namespace("TestNamespace")) { Id = 3 } },
            new CompositeMethod() { Id = 2, Name = "Method2", ReturnType = new SimulatedType("int", new Namespace("TestNamespace")) { Id = 1 } }
            ]
    };

    public static ClassDto GetClassDto() => new(
            1,
            "TestClass1",
            false,
            false,
            null,
            new NamespaceDto(1, "TestNamespace", null),
            [
                new InterfaceDto(1, "Interface1"),
                new InterfaceDto(2, "Interface2")
            ],
            [
                new(1, AccessDto.Public, "Attribute1", false, new SimulatedTypeDto(1, "int"), new SimulatedTypeDto(1, "int")),
                new(2, AccessDto.Public, "Attribute2", false, new SimulatedTypeDto(2, "string"), new SimulatedTypeDto(2, "string"))
            ],
            [
                new MethodDto(1, "Method1", false, false, false, false, false,new(3, "void"), AccessDto.Public,
                    [
                        new ParameterDto(1, "param1", new(2, "string")),
                        new ParameterDto(2, "param2", new(3, "paramType3"))
                    ],
                    [
                        new LocalVariableDto(1, "localVar1", new(1, "int"), new(1, "int")),
                        new LocalVariableDto(2, "localVar2", new(4, "localVarType1"), new(4, "localVarType1"))
                    ],
                    [
                        new Domain.Dtos.InnerMethodLinkDto(1, "source1", "innerMethod1", [new ParameterInstanceDto(1, "param1", new SimulatedTypeDto(2, "string"))]),
                        new Domain.Dtos.InnerMethodLinkDto(2, "source2", "innerMethod2", [])
                    ]
                ),
                new MethodDto(2, "Method2", false, false, false, false,false, new(1, "int"), AccessDto.Public,
                    [
                        new ParameterDto(1, "param1", new(2, "string")),
                        new ParameterDto(3, "param3", new(4, "paramType4"))
                    ],
                    [
                        new LocalVariableDto(1, "localVar1", new(1, "int"), new(1, "int")),
                        new LocalVariableDto(3, "localVar3", new(4, "localVarType3"), new(4, "localVarType3"))
                    ],
                    [
                        new Domain.Dtos.InnerMethodLinkDto(1, "source1", "innerMethod1", []),
                        new Domain.Dtos.InnerMethodLinkDto(3, "source3", "innerMethod3", [])
                    ]
                )
            ]);

    public static ClassListDto GetClassListDto() => new(
        [
            new ClassBasicInfoDto(1, "TestClass1"),
            new ClassBasicInfoDto(2, "TestClass2")
        ]);

    public static AddClassInitialDataArgs GetClassDataDto() => new("TestClass1", false, false);

    public static AddMethodArgs GetAddMethodArgs()
        => new("Method1", false, false, false, false, false, "string", "public",
            [
                new AddParameterArgs("param1", "string"),
                new AddParameterArgs("param2", "int")
            ],
            [
                new AddLocalVariableArgs("localVar1", "int", "int"),
                new AddLocalVariableArgs("localVar2", "string", "string")
            ],
            [
                new AddInnerMethodCallArgs(1, "innerMethod1", []),
                new AddInnerMethodCallArgs(2, "innerMethod2", [])
            ]
        );

    public static AddParameterArgs GetAddParameterArgs()
        => new("param1", "string");

    public static AddLocalVariableArgs GetAddLocalVariableArgs()
        => new("localVar1", "int", "int");

    public static AddInnerMethodCallArgs GetAddInnerMethodCallArgs()
        => new(1, "innerMethod1", []);

    public static ExecuteMethodDto GetExecuteMethodDto()
        => new(1, 1, [], TransformerTestData.GetTransformerNameTestData());

    public static ExecutedMethodResultDto GetExecutedMethodResultDto()
        => new("TestClass1.metodo1(Clase2 obj)");
}
