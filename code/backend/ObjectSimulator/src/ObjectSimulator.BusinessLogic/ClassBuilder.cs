using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Entities;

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
        SimulatedType simulatedType,
        Access accessType
    )
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Attribute name cannot be null or whitespace.");
        }

        if(simulatedType == null)
        {
            throw new ArgumentException(nameof(simulatedType), "Simulated type cannot be null.");
        }

        if(accessType == null)
        {
            throw new ArgumentException(nameof(accessType), "Access type cannot be null.");
        }

        if(_class == null)
        {
            throw new NullReferenceException("Class not initialized. Please call setInitialValues first.");
        }

        var simulatedAttribute = new SimulatedAttribute(
            name: name,
            simulatedType: simulatedType,
            accessType: accessType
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
            throw new ArgumentException("Method name cannot be null or whitespace.");
        }

        if(returnSimulatedType == null)
        {
            throw new ArgumentException(nameof(returnSimulatedType), "Return type cannot be null.");
        }

        if(accessType == null)
        {
            throw new ArgumentException(nameof(accessType), "Access type cannot be null.");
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
            method.AddInnerMethod(innerMethod.Source,innerMethod.InnerMethod);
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
