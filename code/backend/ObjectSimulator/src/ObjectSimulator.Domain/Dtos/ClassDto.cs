namespace ObjectSimulator.Domain.Dtos;

public record ClassDto(
    int? Id,
    string Name,
    bool IsAbstract,
    bool IsSealed,
    ClassDto? BaseClass,
    List<AttributeDto> Attributes,
    List<MethodDto> Methods
) : SimulatedTypeDto(Id, Name);
