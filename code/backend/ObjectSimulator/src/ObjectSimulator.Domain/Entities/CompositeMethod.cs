namespace ObjectSimulator.Domain.Entities;

public class CompositeMethod : Method
{
    public CompositeMethod()
    {
    }

    public CompositeMethod(string name, bool isAbstract, bool isSealed, SimulatedType? declaringSimulatedType,
        SimulatedType returnSimulatedType,
        Access accessType, List<Parameter>? parameters = null, List<LocalVariable>? localVariables = null,
        List<InnerMethodLink>? innerMethods = null)
        : base(name, isAbstract, isSealed, declaringSimulatedType, returnSimulatedType,
            accessType, parameters, localVariables, innerMethods)
    {
    }

    public override void AddInnerMethod(string source, Method innerMethod)
    {
        var innerMethodLink = new InnerMethodLink(source, innerMethod);
        InnerMethods.Add(innerMethodLink);
    }

    public override void AddParameter(Parameter parameter)
    {
        if(Parameters.Contains(parameter))
        {
            throw new InvalidOperationException("Parameter with same name already exists.");
        }

        Parameters.Add(parameter);
    }

    public override void AddLocalVariable(LocalVariable localVariable)
    {
        if(LocalVariables.Contains(localVariable))
        {
            throw new InvalidOperationException("Local variable with same name already exists.");
        }

        LocalVariables.Add(localVariable);
    }
    
    public override string Execute(List<int>? callStack = null, int indentationLevel = 0)
    {
        callStack ??= [];
        callStack.Add(Id);

        var returnValue = Name + "(";

        foreach(var parameter in Parameters)
        {
            returnValue += parameter.SimulatedType.Name + ", ";
        }
        
        if(Parameters.Count > 0)
        {
            returnValue = returnValue.Remove(returnValue.Length - 2);
        }
        
        returnValue += ")";
        
        return returnValue;
    }
}
