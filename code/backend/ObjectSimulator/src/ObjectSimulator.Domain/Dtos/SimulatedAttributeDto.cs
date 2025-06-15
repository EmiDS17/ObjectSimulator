namespace ObjectSimulator.Domain.Dtos;

public record AttributeDto(int? Id, AccessDto AccessType, string Name, bool IsStatic, SimulatedTypeDto ReferenceType, SimulatedTypeDto InstanceType);
