using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions.DTOS;

public record ClassMethodDto
{
    public string Name { get; set; } = null!;
    public string SimulatedType { get; set; } = null!;
    public int AccessType { get; set; } = default!;
    public bool IsAbstract { get; set; }
    public bool IsSealed { get; set; }
    public List<MethodParameterDto> Parameters { get; set; } = null!;
    public List<MethodLocalVariableDto> LocalVariables { get; set; } = null!;
    public List<InnerMethodLinkDto>? InnerMethods { get; set; } = null!;

    public ClassMethodDto(string name, string simulatedType, int accessType, bool isAbstract, bool isSealed,
        List<MethodParameterDto> parameters, List<MethodLocalVariableDto> localVariables, List<InnerMethodLinkDto>? innerMethods)
    {
        Name = name;
        SimulatedType = simulatedType;
        AccessType = accessType;
        IsAbstract = isAbstract;
        IsSealed = isSealed;
        Parameters = parameters;
        LocalVariables = localVariables;
        InnerMethods = innerMethods;
    }
}
