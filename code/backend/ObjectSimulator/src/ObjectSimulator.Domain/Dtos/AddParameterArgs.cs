using System.Diagnostics.CodeAnalysis;

namespace ObjectSimulator.Domain.Dtos;

public record AddParameterArgs()
{
    public string ParameterName { get; init; } = null!;
    public string SimulatedTypeName { get; init; } = null!;

    public AddParameterArgs(string name, string simulatedTypeName)
        : this()
    {
        ParameterName = name;
        SimulatedTypeName = simulatedTypeName;
    }
}
