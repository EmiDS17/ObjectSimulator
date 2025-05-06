using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

[ExcludeFromCodeCoverage]
public record InnerMethodLinkDto
{
    public string Source { get; set; } = null!;
    public int innerMethodId { get; set; } = default!;
    
    public InnerMethodLinkDto(string source, int innerMethodId)
    {
        Source = source;
        this.innerMethodId = innerMethodId;
    }
}

