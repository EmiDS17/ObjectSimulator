using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassBuilder
{  
    public void reset();
    
    public void setInitialValues(
        string name,
        bool isAbstract,
        bool isSealed,
        Class? baseClass
    );
    
    public void addAttribute(
        string name,
        SimulatedType simulatedType,
        Access accessType
    );
    
    public void addMethod(
        string name,
        bool isAbstract,
        bool isSealed,
        SimulatedType returnSimulatedType,
        Access accessType,
        List<Parameter> parameters,
        List<LocalVariable> localVariables,
        List<InnerMethodLink>? innerMethods
    );
    
    public Class getClass();
}
