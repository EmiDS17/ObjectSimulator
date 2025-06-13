using System.ComponentModel.DataAnnotations.Schema;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public class ParameterInstance() : IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    
    public string ParameterName { get; init; } = null!;
    public SimulatedType InstanceType { get; init; } = null!;
    public int InstanceTypeId { get; init; }
    
    public ParameterInstance(string parameterName, SimulatedType instanceType) : this()
    {
        ParameterName = parameterName;
        InstanceType = instanceType;
        InstanceTypeId = instanceType.Id;
    }
}
