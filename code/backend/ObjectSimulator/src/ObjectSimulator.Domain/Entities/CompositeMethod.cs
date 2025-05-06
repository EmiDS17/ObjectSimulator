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
    
    public override string executeMethod(List<int>llamadas, int Tabs)
    {
        // if(llamadas.Contains(Id))
        // {
        //     return "";
        //     //throw new InvalidOperationException("No papi");
        // }
        if(Tabs > 10)
        {
            return "";
        }
        
        
        var retorno = Name + "(";
        
        foreach(var parameter in Parameters)
        {
            retorno += parameter.Name + ",";
        }
        
        retorno += ")";
        
        retorno += "\n";
        Tabs++;
        for(var i = 0; i < Tabs; i++)
        {
            retorno += "\t";
        }
        llamadas.Add(Id);
        foreach(var inner in InnerMethods)
        {
            retorno += inner.Source+".";
            retorno += inner.InnerMethod.executeMethod(llamadas,Tabs);
        }

        return retorno;
    }
}
