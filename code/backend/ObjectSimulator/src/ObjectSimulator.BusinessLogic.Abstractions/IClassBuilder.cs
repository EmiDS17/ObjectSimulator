using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassBuilder
{
    public void Reset();

    public void SetInitialValues(
        string name,
        bool isAbstract,
        bool isSealed,
        Class? baseClass
    );

    public void AddAttribute(
        string name,
        SimulatedType referenceType,
        SimulatedType instanceType,
        Access accessType
    );

    public void AddMethod(
        string name,
        bool isAbstract,
        bool isSealed,
        SimulatedType returnSimulatedType,
        Access accessType,
        List<Parameter> parameters,
        List<LocalVariable> localVariables,
        List<InnerMethodLink>? innerMethods
    );

    public Class GetClass();
}
