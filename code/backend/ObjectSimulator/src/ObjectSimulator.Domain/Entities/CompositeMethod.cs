using System.Text;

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

        var sb = new StringBuilder();

        sb.Append(Name);
        sb.Append('(');
        sb.Append(string.Join(", ", Parameters.Select(p => p.SimulatedType.Name)));
        sb.Append(')');

        if(InnerMethods.Count <= 0)
        {
            return sb.ToString();
        }

        indentationLevel++;
        sb.AppendLine();
        foreach (var innerMethodLink in InnerMethods)
        {
            sb.Append(new string(' ', indentationLevel * 4));
            sb.Append(innerMethodLink.Source);
            sb.Append('.');
            sb.Append(innerMethodLink.InnerMethod.Execute(callStack, indentationLevel + 1));
            sb.AppendLine();
        }

        return sb.ToString().TrimEnd();
    }
}
