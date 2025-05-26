namespace ObjectSimulator.Domain.Entities;

public class Interface(string name) : SimulatedType(name)
{
    public override bool CanBeInstantiatedBy(SimulatedType referenceType)
    {
        return referenceType.CanInstantiate(this);
    }

    protected override bool CanInstantiate(SimulatedType objectType) => false;
    protected internal override bool CanInstantiate(Class objectType) => objectType.ImplementsInterface(this);
}
