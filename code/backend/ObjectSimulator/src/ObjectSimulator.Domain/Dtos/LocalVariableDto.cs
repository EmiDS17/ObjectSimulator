namespace ObjectSimulator.Domain.Dtos;

public record LocalVariableDto(
    int? id,
    string Name,
    SimulatedTypeDto ReferenceType,
    SimulatedTypeDto InstanceType
);
