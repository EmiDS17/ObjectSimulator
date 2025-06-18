using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.Domain.Entities;

public class Class : SimulatedType
{
    public static int ObjectClassId = 4;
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

    public virtual List<SimulatedAttribute> Attributes { get; set; } = [];
    public virtual List<Interface> Interfaces { get; set; } = [];

    public Class()
    {
    }

    public Class(string name, bool isAbstract, bool isSealed, Class? baseClass, Namespace @namespace) : base(name,
        @namespace)
    {
        ValidateAbstractAndSealed(isAbstract, isSealed);

        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = ValidateBaseClass(baseClass);
    }

    #region Instantiation logic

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

        return objectType.Equals(this) || objectType.BaseClass?.CanBeInstantiatedBy(this) == true;
    }

    protected internal bool ImplementsInterface(Interface interfaceToAdd)
    {
        return Interfaces.Contains(interfaceToAdd) || BaseClass?.ImplementsInterface(interfaceToAdd) == true;
    }

    #endregion

    #region Attributes logic

    public void AddAttribute(SimulatedAttribute simulatedAttribute)
    {
        ValidateAttributeExistence(simulatedAttribute);

        Attributes.Add(simulatedAttribute);
    }

    public void RemoveAttribute(SimulatedAttribute simulatedAttribute)
    {
        if(!Attributes.Remove(simulatedAttribute))
        {
            throw new ResourceNotFoundException("Attribute not found.");
        }
    }

    #endregion

    #region Interfaces logic

    public void ImplementInterface(Interface interfaceToAdd, List<Method> implementingMethods)
    {
        CheckIfIsAlreadyImplemented(interfaceToAdd);

        CheckRequiredMethods(interfaceToAdd, implementingMethods);

        AddRequiredMethods(implementingMethods);

        Interfaces.Add(interfaceToAdd);
    }

    public void RemoveInterface(Interface interfaceToRemove)
    {
        if(!Interfaces.Remove(interfaceToRemove))
        {
            throw new ResourceNotFoundException($"Interface {interfaceToRemove.Name} not found.");
        }
    }

    #endregion

    #region Methods logic

    public override void AddMethod(Method method)
    {
        ValidateSealedMethodOverride(method);
        ValidateAbstractMethod(method);

        base.AddMethod(method);
    }

    public override IReadOnlyList<Method> GetPublicOrProtectedMethods()
    {
        List<Method> ownMethods = Methods;

        IReadOnlyList<Method> baseMethods = BaseClass?.GetPublicOrProtectedMethods() ?? [];

        var methodsFromBaseNotOverridden = baseMethods
            .Where(bm => !ownMethods.Any(om => om.Equals(bm)))
            .ToList();

        var allMethods = ownMethods.Concat(methodsFromBaseNotOverridden).ToList();

        var publicAndProtectedMethods = allMethods
            .Where(m => m.AccessType.Name.Equals("public", StringComparison.OrdinalIgnoreCase) ||
                        m.AccessType.Name.Equals("protected", StringComparison.OrdinalIgnoreCase))
            .ToList();

        return publicAndProtectedMethods;
    }

    public override IReadOnlyList<Method> GetPublicMethods()
    {
        return GetPublicOrProtectedMethods()
            .Where(m => m.AccessType.Name.Equals("public", StringComparison.OrdinalIgnoreCase)).ToList();
    }

    #endregion

    public static ClassDto? ToDto(Class? cls)
    {
        if(cls == null)
        {
            return null;
        }

        if(string.IsNullOrWhiteSpace(cls.Name))
        {
            throw new BusinessException("The 'Name' property cannot be null or empty.");
        }

        return new ClassDto(
            cls.Id,
            cls.Name,
            cls.IsAbstract,
            cls.IsSealed,
            ToDto(cls.BaseClass)?.BaseClass ?? new ClassDto(1, "object", false, false, null,
                new NamespaceDto(1, "system", null), [], [], []),
            Namespace.ToDto(cls.Namespace),
            cls.Interfaces.ConvertAll(Interface.ToDto),
            cls.Attributes.ConvertAll(SimulatedAttribute.ToDto),
            cls.Methods.ConvertAll(Method.ToDto)
        );
    }

    #region Auxiliary Methods

    private void ValidateSealedMethodOverride(Method method)
    {
        Method? baseClassMethod = BaseClass?.GetPublicOrProtectedMethods().FirstOrDefault(m => m.Equals(method));

        if(method.IsSealed && baseClassMethod is null)
        {
            throw new BusinessException("Method cannot be sealed because it is not an override.");
        }

        if(baseClassMethod is { IsSealed: true })
        {
            throw new BusinessException("Cannot override a sealed method.");
        }

        if(method.IsOverride && baseClassMethod is null)
        {
            throw new BusinessException("Cannot override a method that does not exist in the base class.");
        }

        if(method.IsOverride && baseClassMethod is not null && !baseClassMethod.IsVirtual)
        {
            throw new BusinessException("Cannot override a method that is not virtual in the base class.");
        }
    }

    private static Class? ValidateBaseClass(Class? baseClass)
    {
        if(baseClass is { IsSealed: true })
        {
            throw new BusinessException("Cannot inherit from a sealed class.");
        }

        return baseClass;
    }

    private static void ValidateAbstractAndSealed(bool isAbstract, bool isSealed)
    {
        if(isAbstract && isSealed)
        {
            throw new BusinessException("A class cannot be both abstract and sealed.");
        }
    }

    private void ValidateAttributeExistence(SimulatedAttribute simulatedAttribute)
    {
        if(Attributes.Contains(simulatedAttribute))
        {
            throw new InvalidResourceException("Attribute with the same name already exists.");
        }
    }

    private void ValidateAbstractMethod(Method method)
    {
        if(method.IsAbstract)
        {
            IsAbstract = true;
        }
    }

    private void CheckIfIsAlreadyImplemented(Interface interfaceToAdd)
    {
        if(Interfaces.Contains(interfaceToAdd))
        {
            throw new InvalidResourceException($"Interface {interfaceToAdd.Name} is already implemented.");
        }
    }

    private void CheckRequiredMethods(Interface interfaceToAdd, List<Method> implementingMethods)
    {
        foreach(var method in interfaceToAdd.Methods)
        {
            if(!GetPublicMethods().Contains(method) && !implementingMethods.Contains(method))
            {
                throw new BusinessException($"Interface {interfaceToAdd.Name} requires methods to be implemented.");
            }
        }
    }

    private void AddRequiredMethods(List<Method> implementingMethods)
    {
        var requiredMethods = implementingMethods.Except(GetPublicMethods());
        foreach(var method in requiredMethods)
        {
            AddMethod(method);
        }
    }

    #endregion
}
