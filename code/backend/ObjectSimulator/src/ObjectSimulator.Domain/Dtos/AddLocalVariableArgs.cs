using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

[ExcludeFromCodeCoverage]
public record AddLocalVariableArgs()
{
    public string LocalVariableName { get; init; } = null!;
    public string SimulatedTypeName { get; init; } = null!;

    public AddLocalVariableArgs(string name, string simulatedTypeName)
        : this()
    {
        LocalVariableName = name;
        SimulatedTypeName = simulatedTypeName;
    }
}
