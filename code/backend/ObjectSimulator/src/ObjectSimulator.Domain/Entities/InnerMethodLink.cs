using System.ComponentModel.DataAnnotations.Schema;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Interfaces;

namespace ObjectSimulator.Domain.Entities;

public class InnerMethodLink() : IIdentifiable
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }

    public string Source { get; set; } = null!;

    public virtual Method InnerMethod { get; set; } = null!;
    public int InnerMethodId { get; set; }

    public virtual List<ParameterInstance> ParameterInstances { get; set; } = null!;

    public InnerMethodLink(string source, Method innerMethod, List<ParameterInstance> parameterInstances) : this()
    {
        Source = source;
        InnerMethod = innerMethod;
        ParameterInstances = parameterInstances;
    }

    public static InnerMethodLinkDto ToDto(InnerMethodLink innerMethodLink)
    {
        return new InnerMethodLinkDto(innerMethodLink.Id, innerMethodLink.Source, innerMethodLink.InnerMethod.Name,
            innerMethodLink.ParameterInstances.ConvertAll(ParameterInstance.ToDto));
    }
}
