using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

[ExcludeFromCodeCoverage]
public record MethodLocalVariableDto
{
    public string Name { get; set; } = null!;
    public string ReferenceType { get; set; } = null!;
    public string InstanceType { get; set; } = null!;

    public MethodLocalVariableDto(string name, string referenceType, string instanceType)
    {
        Name = name;
        ReferenceType = referenceType;
        InstanceType = instanceType;
    }
}
