using System.Diagnostics.CodeAnalysis;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.Domain.Entities;

[ExcludeFromCodeCoverage]
public class CompositeMethod : Method
{
    public CompositeMethod()
        : base(
            name: "DefaultName",
            isAbstract: false,
            isSealed: false,
            returnType: new SimulatedType("DefaultType"),
            accessType: new Access("Access"),
            parameters: null,
            localVariables: null,
            innerMethods: null)
    {
    }

    public CompositeMethod(string name, bool isAbstract, bool isSealed, SimulatedType returnSimulatedType,
        Access accessType, List<Parameter>? parameters = null, List<LocalVariable>? localVariables = null,
        List<InnerMethodLink>? innerMethods = null)
        : base(name, isAbstract, isSealed, returnSimulatedType,
            accessType, parameters, localVariables, innerMethods)
    {
    }

    public override void AddInnerMethod(string source, Method innerMethod)
    {
        var innerMethodLink = new InnerMethodLink(source, innerMethod);
        InnerMethods.Add(innerMethodLink);
    }

    public override void AddParameter(Parameter parameter)
    {
        if(Parameters.Contains(parameter))
        {
            throw new InvalidOperationException("Parameter with same name already exists.");
        }

        Parameters.Add(parameter);
    }

    public override void AddLocalVariable(LocalVariable localVariable)
    {
        if(LocalVariables.Contains(localVariable))
        {
            throw new InvalidOperationException("Local variable with same name already exists.");
        }

        LocalVariables.Add(localVariable);
    }

    public static CompositeMethodDto ToDto(CompositeMethod method)
    {
        ArgumentNullException.ThrowIfNull(method);

        if(string.IsNullOrWhiteSpace(method.Name))
        {
            throw new ArgumentException("The method 'Name' cannot be null or empty.", nameof(method));
        }

        if(method.ReturnType == null)
        {
            throw new ArgumentNullException(nameof(method), "'ReturnType' cannot be null.");
        }

        if(method.AccessType == null)
        {
            throw new ArgumentNullException(nameof(method), "Access type cannot be null.");
        }

        if(method.Parameters == null)
        {
            throw new ArgumentNullException(nameof(method), "Parameters cannot be null.");
        }

        if(method.LocalVariables == null)
        {
            throw new ArgumentNullException(nameof(method), "Local variables cannot be null.");
        }

        if(method.InnerMethods == null)
        {
            throw new ArgumentNullException(nameof(method), "Inner methods cannot be null.");
        }

        return new CompositeMethodDto(
            method.Id,
            method.Name,
            method.IsAbstract,
            method.IsSealed,
            SimulatedType.ToDto(method.ReturnType),
            Access.ToDto(method.AccessType),
            method.Parameters.ConvertAll<ParameterDto>(Parameter.ToDto),
            method.LocalVariables.ConvertAll<LocalVariableDto>(LocalVariable.ToDto),
            method.InnerMethods.ConvertAll<InnerMethodLinkDto>(InnerMethodLink.ToDto)
        );
    }

    public static CompositeMethod FromDto(CompositeMethodDto compositeMethod)
    {
        ArgumentNullException.ThrowIfNull(compositeMethod);

        if(string.IsNullOrWhiteSpace(compositeMethod.Name))
        {
            throw new ArgumentException("The method 'Name' cannot be null or empty.", nameof(compositeMethod));
        }

        return new CompositeMethod(
            compositeMethod.Name,
            compositeMethod.IsAbstract,
            compositeMethod.IsSealed,
            SimulatedType.FromDto(compositeMethod.ReturnType),
            Access.FromDto(compositeMethod.AccessType),
            compositeMethod.Parameters.ConvertAll<Parameter>(Parameter.FromDto),
            compositeMethod.LocalVariables.ConvertAll<LocalVariable>(LocalVariable.FromDto),
            compositeMethod.InnerMethods.ConvertAll<InnerMethodLink>(InnerMethodLink.FromDto)
        );
    }
}
