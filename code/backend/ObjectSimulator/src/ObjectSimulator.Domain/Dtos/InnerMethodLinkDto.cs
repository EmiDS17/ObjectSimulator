namespace ObjectSimulator.Domain.Dtos;

public record InnerMethodLinkDto(int? Id, string Source, string MethodName, List<ParameterInstanceDto> ParameterInstances);
