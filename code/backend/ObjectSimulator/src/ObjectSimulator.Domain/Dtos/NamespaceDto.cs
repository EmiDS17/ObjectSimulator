namespace ObjectSimulator.Domain.Dtos;

public record NamespaceDto(int? Id, string Name, NamespaceDto? Parent);
