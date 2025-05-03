namespace ObjectSimulator.Domain.Dtos;

public record MethodDto(int? Id, string Name, bool IsAbstract, bool IsSealed, AccessDto Access, SimulatedTypeDto ReturnType, List<ParameterDto> Parameters);
