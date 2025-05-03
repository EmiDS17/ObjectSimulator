using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record ClassDto(
    int? Id,
    string Name,
    bool IsAbstract,
    bool IsSealed,
    SimulatedTypeDto? BaseClass,
    List<AttributeDto> Attributes,
    List<MethodDto> Methods
);
