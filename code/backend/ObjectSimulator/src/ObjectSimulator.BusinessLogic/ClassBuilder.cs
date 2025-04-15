using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class ClassBuilder : IClassBuilder
{
    private Class _class = null!;
    
    public void reset()
    {
        _class = null!;
    }
    
    public void setInitialValues(
        string name,
        bool isAbstract,
        bool isSealed,
        Class? baseClass
    )
    {
        throw new NotImplementedException();
    }
    
    public void addAttribute(
        string name,
        SimulatedType simulatedType,
        Access accessType
    )
    {
        throw new NotImplementedException();
    }
    
    public void addMethod(
        string name,
        bool isAbstract,
        bool isSealed,
        SimulatedType returnSimulatedType,
        Access accessType,
        List<Parameter> parameters,
        List<LocalVariable> localVariables,
        List<CompositeMethod>? innerMethods
    )
    {
        throw new NotImplementedException();
    }
    
    public Class getClass()
    {
        return _class;
    }
}
