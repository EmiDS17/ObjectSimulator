using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions.DTOS;

public record ClassAttributeDto
{
    public int Id { get; set; } = default!;
    public string Name { get; set; } = null!;
    public string SimulatedType { get; set; } = null!;
    public int AccessType { get; set; } = default!;
    
    public ClassAttributeDto(string name, string simulatedType, int accessType, int id = default!) 
    {
        Id = id;
        Name = name;
        SimulatedType = simulatedType;
        AccessType = accessType;
    }
    
}
