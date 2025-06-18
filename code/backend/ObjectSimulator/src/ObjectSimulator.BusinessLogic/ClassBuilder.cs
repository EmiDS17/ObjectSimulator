using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class ClassBuilder : IClassBuilder
{
    private Class _class = null!;

    public void Reset()
    {
        _class = null!;
    }

    public void SetInitialValues(
        string name,
        bool isAbstract = false,
        bool isSealed = false,
        Class? baseClass = null,
        Namespace @namespace = null!
    )
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Class name cannot be null or whitespace.");
        }

        _class = new Class(
            name: name,
            isAbstract: isAbstract,
            isSealed: isSealed,
            baseClass: baseClass,
            @namespace: @namespace
        );
    }

    public void AddAttribute(string name,
        bool isStatic,
        SimulatedType referenceType,
        SimulatedType instanceType,
        Access accessType)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessException("Attribute name cannot be null or whitespace.");
        }

        if(referenceType == null)
        {
            throw new ResourceNotFoundException("Simulated type cannot be null.");
        }

        if(instanceType == null)
        {
            throw new ResourceNotFoundException("Instance type cannot be null.");
        }

        if(accessType == null)
        {
            throw new ResourceNotFoundException("Access type cannot be null.");
        }

        if(_class == null)
        {
            throw new NullReferenceException("Class not initialized. Please call setInitialValues first.");
        }

        var simulatedAttribute = new SimulatedAttribute(
            name: name, isStatic: isStatic,
            accessType: accessType,
            referenceType: referenceType,
            instanceType: instanceType
        );

        _class.AddAttribute(simulatedAttribute);
    }

    public void AddMethod(Method methodToAdd)
    {
        if(_class == null)
        {
            throw new NullReferenceException("Class not initialized. Please call setInitialValues first.");
        }

        _class.AddMethod(methodToAdd);
    }

    public Class GetClass()
    {
        if(_class == null)
        {
            throw new NullReferenceException("Class not initialized. Please call setInitialValues first.");
        }

        return _class;
    }
}
