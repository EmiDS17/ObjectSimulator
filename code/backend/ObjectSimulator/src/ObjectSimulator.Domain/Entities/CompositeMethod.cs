namespace ObjectSimulator.Domain.Entities;

public class CompositeMethod : Method
{
    public CompositeMethod()
        : base(
            name: "DefaultName",
            isAbstract: false,
            isSealed: false,
            returnType: new SimulatedType("DefaultType"),
            accessType: new Access(),
            parameters: null,
            localVariables: null,
            innerMethods: null)
    {
    }

    public CompositeMethod(string name, bool isAbstract, bool isSealed, SimulatedType returnSimulatedType,
        Access accessType, List<Parameter>? parameters, List<LocalVariable>? localVariables,
        List<(string Source, Method Method)>? innerMethods)
        : base(name, isAbstract, isSealed, returnSimulatedType,
            accessType, parameters, localVariables, innerMethods)
    {
    }

    public override void AddInnerMethod((string Source, Method Method) innerMethod)
    {
        throw new NotImplementedException();
    }
}
