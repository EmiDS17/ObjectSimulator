using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record AttributeDto(int? Id, AccessDto AccessType, string Name, SimulatedTypeDto SimulatedType);
