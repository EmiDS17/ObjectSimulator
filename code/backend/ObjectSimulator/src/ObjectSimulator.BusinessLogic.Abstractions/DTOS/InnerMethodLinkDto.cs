namespace ObjectSimulator.BusinessLogic.Abstractions.DTOS;

public record InnerMethodLinkDto
{
    
    public string Source { get; set; } = null!;
    public int innerMethodId { get; set; } = default!;
    
};
