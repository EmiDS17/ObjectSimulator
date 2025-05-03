using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record LocalVariableDto(
    int? id,
    string Name,
    SimulatedTypeDto SimulatedType
);
