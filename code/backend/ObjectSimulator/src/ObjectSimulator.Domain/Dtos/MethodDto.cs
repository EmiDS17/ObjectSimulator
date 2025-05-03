using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record MethodDto(int? Id, string Name, bool IsAbstract, bool IsSealed, AccessDto Access, SimulatedTypeDto ReturnType, List<ParameterDto> Parameters);
