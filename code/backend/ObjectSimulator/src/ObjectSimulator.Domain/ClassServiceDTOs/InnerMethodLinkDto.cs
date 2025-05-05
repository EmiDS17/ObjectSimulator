using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.ClassServiceDTOs;

[ExcludeFromCodeCoverage]
public record InnerMethodLinkDto
{
    public string Source { get; set; } = null!;
    public int innerMethodId { get; set; } = default!;
}
