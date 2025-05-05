using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

[ExcludeFromCodeCoverage]
public record InnerMethodLinkDto
{
    public string Source { get; set; } = null!;
    public int innerMethodId { get; set; } = default!;
}
