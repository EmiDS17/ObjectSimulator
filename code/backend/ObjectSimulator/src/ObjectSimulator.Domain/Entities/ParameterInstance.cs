using System.ComponentModel.DataAnnotations.Schema;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public class ParameterInstance() : IIdentifiable
{
    [field: DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    
    public string ParameterName { get; init; } = null!;
    public virtual SimulatedType InstanceType { get; init; } = null!;
    public int InstanceTypeId { get; init; }
    
    public ParameterInstance(string parameterName, SimulatedType instanceType) : this()
    {
        ParameterName = parameterName;
        InstanceType = instanceType;
        InstanceTypeId = instanceType.Id;
    }
    
    public static ParameterInstanceDto ToDto(ParameterInstance parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        if(string.IsNullOrWhiteSpace(parameter.ParameterName))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(parameter));
        }

        return new ParameterInstanceDto(parameter.Id, parameter.ParameterName, SimulatedType.ToDto(parameter.InstanceType));
    }
}
