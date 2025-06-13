using System.Text;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Entities;

public class CompositeMethod : Method
{
    public CompositeMethod()
    {
    }

    public CompositeMethod(string name, bool isAbstract, bool isSealed, bool isStatic,
        bool isVirtual, bool isOverride,
        SimulatedType? declaringSimulatedType,
        SimulatedType returnSimulatedType,
        Access accessType, List<Parameter>? parameters = null, List<LocalVariable>? localVariables = null,
        List<InnerMethodLink>? innerMethods = null)
        : base(name, isAbstract, isSealed, isStatic, isVirtual, isOverride, declaringSimulatedType, returnSimulatedType,
            accessType, parameters, localVariables, innerMethods)
    {
        ValidateAbstractAndSealed(isAbstract, isSealed);

        ValidateAbstractAndStatic(isAbstract, isStatic);

        ValidateVirtualAndStatic(isStatic);

        ValidateOverrideAndStatic(isStatic, isOverride);

        ValidateSealedAndVirtual(isSealed, isVirtual);
    }

    public override void AddInnerMethod(string source, Method innerMethod, List<ParameterInstance> parameterInstances)
    {
        var innerMethodLink = new InnerMethodLink(source, innerMethod, parameterInstances);
        InnerMethods.Add(innerMethodLink);
    }

    public override void AddParameter(Parameter parameter)
    {
        if(Parameters.Contains(parameter))
        {
            throw new InvalidResourceException("Parameter with same name already exists.");
        }

        Parameters.Add(parameter);
    }

    public override void AddLocalVariable(LocalVariable localVariable)
    {
        if(LocalVariables.Contains(localVariable))
        {
            throw new InvalidResourceException("Local variable with same name already exists.");
        }

        LocalVariables.Add(localVariable);
    }

    public override string Execute(List<ParameterInstance> parameterInstances, List<int>? callStack = null,
        int indentationLevel = 0)
    {
        callStack ??= [];
        if(callStack.Contains(Id))
        {
            throw new BusinessException("Uncontrolled recursion can cause infinite execution or a stack overflow.");
        }

        callStack.Add(Id);

        var sb = new StringBuilder();

        sb.Append(Name);
        sb.Append('(');
        sb.Append(string.Join(", ", parameterInstances.Select(p => p.InstanceType.Name)));
        sb.Append(')');

        if(InnerMethods.Count > 0)
        {
            indentationLevel++;
            sb.AppendLine();
            foreach(var innerMethodLink in InnerMethods)
            {
                sb.Append(new string(' ', indentationLevel * 4));
                sb.Append(innerMethodLink.Source);
                sb.Append('.');
                sb.Append(innerMethodLink.InnerMethod.Execute(innerMethodLink.ParameterInstances, callStack, indentationLevel + 1));
                sb.AppendLine();
            }
        }

        callStack.Remove(Id);

        return sb.ToString().TrimEnd();
    }

    #region Auxiliary Methods

    private static void ValidateAbstractAndSealed(bool isAbstract, bool isSealed)
    {
        if(isAbstract && isSealed)
        {
            throw new BusinessException("A method cannot be both abstract and sealed.");
        }
    }

    private static void ValidateAbstractAndStatic(bool isAbstract, bool isStatic)
    {
        if(isAbstract && isStatic)
        {
            throw new BusinessException("A method cannot be both abstract and static.");
        }
    }

    private void ValidateVirtualAndStatic(bool isStatic)
    {
        if(IsVirtual && isStatic)
        {
            throw new BusinessException("A method cannot be both virtual and static.");
        }
    }

    private static void ValidateOverrideAndStatic(bool isStatic, bool isOverride)
    {
        if(isOverride && isStatic)
        {
            throw new BusinessException("A method cannot be both override and static.");
        }
    }

    private static void ValidateSealedAndVirtual(bool isSealed, bool isVirtual)
    {
        if(isSealed && isVirtual)
        {
            throw new BusinessException("A method cannot be both sealed and virtual.");
        }
    }

    #endregion
}
