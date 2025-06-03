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
        Class? baseClass = null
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
            baseClass: baseClass
        );
    }

    public void AddAttribute(
        string name,
        SimulatedType referenceType,
        SimulatedType instanceType,
        Access accessType
    )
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
            name: name,
            accessType: accessType,
            referenceType: referenceType,
            instanceType: referenceType
        );

        _class.AddAttribute(simulatedAttribute);
    }

    public void AddMethod(
        string name,
        bool isAbstract,
        bool isSealed,
        SimulatedType returnSimulatedType,
        Access accessType,
        List<Parameter> parameters,
        List<LocalVariable> localVariables,
        List<InnerMethodLink>? innerMethods
    )
    {
        if(_class == null)
        {
            throw new NullReferenceException("Class not initialized. Please call setInitialValues first.");
        }

        if(string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessException("Method name cannot be null or whitespace.");
        }

        if(returnSimulatedType == null)
        {
            throw new ResourceNotFoundException("Return type cannot be null.");
        }

        if(accessType == null)
        {
            throw new ResourceNotFoundException("Access type cannot be null.");
        }

        var method = new CompositeMethod(
            name: name,
            isAbstract: isAbstract,
            isSealed: isSealed,
            declaringSimulatedType: null,
            returnSimulatedType: returnSimulatedType,
            accessType: accessType,
            parameters: [],
            localVariables: [],
            innerMethods: []
        );

        foreach(var parameter in parameters)
        {
            method.AddParameter(parameter);
        }

        foreach(var localVariable in localVariables)
        {
            method.AddLocalVariable(localVariable);
        }

        foreach(var innerMethod in innerMethods)
        {
            method.AddInnerMethod(innerMethod.Source, innerMethod.InnerMethod);
        }

        _class.AddMethod(method);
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
