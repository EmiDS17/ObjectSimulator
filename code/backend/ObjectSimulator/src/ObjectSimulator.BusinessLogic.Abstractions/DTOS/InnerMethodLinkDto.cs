namespace ObjectSimulator.BusinessLogic.Abstractions.DTOS;

public record InnerMethodLinkDto
{
    string Source { get; set; } = null!;
    int innerMethodId { get; set; } = default!;
    
};
