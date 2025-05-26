using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Entities;

public class Interface(string name) : SimulatedType(name)
{
    public override bool CanBeInstantiatedBy(SimulatedType referenceType)
    {
        throw new BusinessException("Interfaces cannot be instantiated.");
    }

    protected override bool CanInstantiate(SimulatedType objectType) => false;
    protected internal override bool CanInstantiate(Class objectType) => objectType.ImplementsInterface(this);
}
