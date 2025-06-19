namespace ObjectSimulator.Domain.Dtos;

public record InterfaceListDto(List<AddInterfaceArgs> Interfaces)
{
    public List<AddInterfaceArgs> Interfaces { get; } = Interfaces;
}
