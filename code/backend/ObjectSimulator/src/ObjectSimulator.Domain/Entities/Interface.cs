using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Entities;

public class Interface : SimulatedType
{
    public Interface()
    {
    }

    public Interface(string name, Namespace @namespace) : base(name, @namespace)
    {
    }

    public override bool CanBeInstantiatedBy(SimulatedType referenceType)
    {
        return referenceType.CanInstantiate(this);
    }

    protected override bool CanInstantiate(SimulatedType objectType) => false;

    protected internal override bool CanInstantiate(Class objectType)
    {
        if(objectType.IsAbstract)
        {
            throw new BusinessException("An abstract class cannot be instantiated.");
        }

        return objectType.ImplementsInterface(this);
    }

    public static InterfaceDto ToDto(Interface @interface)
    {
        return new InterfaceDto(
            @interface.Id,
            @interface.Name
        );
    }
}
