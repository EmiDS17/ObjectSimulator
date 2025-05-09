using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

[ExcludeFromCodeCoverage]
public record MethodLocalVariableDto
{
    public string Name { get; set; } = null!;
    public string SimulatedType { get; set; } = null!;

    public MethodLocalVariableDto(string name, string simulatedType)
    {
        Name = name;
        SimulatedType = simulatedType;
    }
}
