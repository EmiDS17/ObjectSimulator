using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record InnerMethodLinkDto(int? id, string Source, InnerMethodLinkDto InnerMethod);
