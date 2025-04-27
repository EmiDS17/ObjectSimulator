namespace ObjectSimulator.Domain.Entities;

public class Class : SimulatedType
{
    private bool _isAbstract;

    public bool IsAbstract
    {
        get => _isAbstract;
        set
        {
            ValidateAbstractAndSealed(value, IsSealed);
            _isAbstract = value;
        }
    }

    private bool _isSealed;

    public bool IsSealed
    {
        get => _isSealed;
        set
        {
            ValidateAbstractAndSealed(IsAbstract, value);
            _isSealed = value;
        }
    }

    private Class? _baseClass;

    public virtual Class? BaseClass
    {
        get => _baseClass;
        set => _baseClass = ValidateBaseClass(value);
    }

    public virtual List<SimulatedAttribute> Attributes { get; set; }

    public Class() : base("ClassName")
    {
        Attributes = [];
    }

    public Class(string name, bool isAbstract, bool isSealed, Class? baseClass,
        List<SimulatedAttribute>? attributes = null,
        List<Method>? methods = null) : base(name, methods)
    {
        ValidateAbstractAndSealed(isAbstract, isSealed);

        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = ValidateBaseClass(baseClass);
        Attributes = attributes ?? [];
    }

    public void AddAttribute(SimulatedAttribute simulatedAttribute)
    {
        if(Attributes.Contains(simulatedAttribute))
        {
            throw new InvalidOperationException("Attribute with the same name already exists.");
        }

        Attributes.Add(simulatedAttribute);
    }

    public void RemoveAttribute(SimulatedAttribute simulatedAttribute)
    {
        ValidateAttributeExistence(simulatedAttribute);

        Attributes.Remove(simulatedAttribute);
    }

    public override void AddMethod(Method method)
    {
        ValidateSealedMethodOverride(method);
        ValidateAbstractMethod(method);

        base.AddMethod(method);
    }

    public override IReadOnlyList<Method> GetMethods()
    {
        var ownMethods = Methods;

        var baseMethods = BaseClass?.GetMethods() ?? new List<Method>();

        var methodsFromBaseNotOverridden = baseMethods
            .Where(bm => !ownMethods.Any(om => om.Equals(bm)))
            .ToList();

        var allMethods = ownMethods.Concat(methodsFromBaseNotOverridden).ToList();

        return allMethods;
    }

    private void ValidateAbstractMethod(Method method)
    {
        if(method.IsAbstract)
        {
            IsAbstract = true;
        }
    }

    private void ValidateSealedMethodOverride(Method method)
    {
        var baseClassMethod = BaseClass?.GetMethods().FirstOrDefault(m => m.Equals(method));

        if(method.IsSealed && baseClassMethod is null)
        {
            throw new InvalidOperationException("Method cannot be sealed because it is not an override.");
        }

        if(baseClassMethod is { IsSealed: true })
        {
            throw new InvalidOperationException("Cannot override a sealed method.");
        }
    }

    private static Class? ValidateBaseClass(Class? baseClass)
    {
        if(baseClass is { IsSealed: true })
        {
            throw new InvalidOperationException("Cannot inherit from a sealed class.");
        }

        return baseClass;
    }

    private static void ValidateAbstractAndSealed(bool isAbstract, bool isSealed)
    {
        if(isAbstract && isSealed)
        {
            throw new InvalidOperationException("A class cannot be both abstract and sealed.");
        }
    }

    private void ValidateAttributeExistence(SimulatedAttribute simulatedAttribute)
    {
        if(!Attributes.Contains(simulatedAttribute))
        {
            throw new InvalidOperationException("Attribute not found.");
        }
    }
}
