using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record ParameterDto(int? Id, string Name, SimulatedTypeDto SimulatedType);
