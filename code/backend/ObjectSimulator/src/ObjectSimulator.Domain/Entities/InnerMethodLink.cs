using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

public class InnerMethodLink()
{
    [ExcludeFromCodeCoverage]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public string Source { get; set; } = null!;

    public int InnerMethodId { get; set; }

    public virtual Method InnerMethod { get; set; } = null!;

    public InnerMethodLink(string source, Method innerMethod) : this()
    {
        Source = source;
        InnerMethod = innerMethod;
    }

    public static InnerMethodLinkDto ToDto(InnerMethodLink innerMethodLink)
    {
        if(innerMethodLink.InnerMethod != null)
        {
            return new InnerMethodLinkDto(innerMethodLink.Id, innerMethodLink.Source, InnerMethodLink.ToDto(innerMethodLink));
        }

        return new InnerMethodLinkDto(innerMethodLink.Id, innerMethodLink.Source, null);
    }

    public static InnerMethodLink FromDto(InnerMethodLinkDto dto)
    {
        if (dto.InnerMethod != null)
        {
            return new InnerMethodLink(dto.Source, InnerMethodLink.FromDto(dto.InnerMethod).InnerMethod);
        }

        return new InnerMethodLink(dto.Source, null);
    }
}
