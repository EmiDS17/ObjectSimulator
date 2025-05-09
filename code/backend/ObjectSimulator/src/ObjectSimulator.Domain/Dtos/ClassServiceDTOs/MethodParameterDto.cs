using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

[ExcludeFromCodeCoverage]
public record MethodParameterDto
{
    public string Name { get; set; } = null!;
    public string SimulatedType { get; set; } = null!;

    public MethodParameterDto(string name, string simulatedType)
    {
        Name = name;
        SimulatedType = simulatedType;
    }
}
