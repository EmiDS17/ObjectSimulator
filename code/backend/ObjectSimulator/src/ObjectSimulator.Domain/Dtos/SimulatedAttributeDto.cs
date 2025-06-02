namespace ObjectSimulator.Domain.Dtos;

public record AttributeDto(int? Id, AccessDto AccessType, string Name, SimulatedTypeDto ReferenceType, SimulatedTypeDto InstanceType);
