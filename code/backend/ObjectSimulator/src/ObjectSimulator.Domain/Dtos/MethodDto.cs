namespace ObjectSimulator.Domain.Dtos;

public record MethodDto(
    int? Id,
    string Name,
    bool IsAbstract,
    bool IsSealed,
    bool IsStatic,
    bool IsVirtual,
    bool IsOverride,
    SimulatedTypeDto ReturnType,
    AccessDto AccessType,
    List<ParameterDto> Parameters,
    List<LocalVariableDto> LocalVariables,
    List<InnerMethodLinkDto> InnerMethods
);
