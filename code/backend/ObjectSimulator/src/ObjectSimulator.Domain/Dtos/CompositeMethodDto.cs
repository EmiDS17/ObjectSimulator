using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record CompositeMethodDto(
    int? Id,
    string Name,
    bool IsAbstract,
    bool IsSealed,
    SimulatedTypeDto ReturnType,
    AccessDto AccessType,
    List<ParameterDto> Parameters,
    List<LocalVariableDto> LocalVariables,
    List<InnerMethodLinkDto> InnerMethods
);
