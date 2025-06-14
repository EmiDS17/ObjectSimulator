using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassBuilder
{
    public void Reset();

    public void SetInitialValues(
        string name,
        bool isAbstract,
        bool isSealed,
        Class baseClass,
        Namespace @namespace
    );

    public void AddAttribute(string name,
        bool isStatic,
        SimulatedType referenceType,
        SimulatedType instanceType,
        Access accessType);

    public void AddMethod(Method method);

    public Class GetClass();
}
