using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;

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

    public virtual List<SimulatedAttribute> Attributes { get; set; } = [];
    public virtual List<Interface> Interfaces { get; set; } = [];

    public Class(string name) : base(name)
    {
    }

    public Class(string name, bool isAbstract, bool isSealed, Class? baseClass) : base(name)
    {
        ValidateAbstractAndSealed(isAbstract, isSealed);

        IsAbstract = isAbstract;
        IsSealed = isSealed;
        BaseClass = ValidateBaseClass(baseClass);
    }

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

    public override void AddMethod(Method method)
    {
        ValidateSealedMethodOverride(method);
        ValidateAbstractMethod(method);

        base.AddMethod(method);
    }

    public void AddInterface(Interface interfaceToAdd)
    {
        CheckIfIsAlreadyImplemented(interfaceToAdd);

        Interfaces.Add(interfaceToAdd);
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

    public override bool CanBeInstantiatedBy(SimulatedType referenceType)
    {
        if(referenceType is not Class && referenceType is not Interface)
        {
            return referenceType.CanInstantiate(this);
        }

        if(referenceType is Class cls)
        {
            return cls.CanInstantiate(this);
        }

        throw new NotImplementedException();
    }

    protected internal override bool CanInstantiate(Class objectType)
    {
        return objectType.Equals(this) || objectType.BaseClass?.CanBeInstantiatedBy(this) == true;
    }

    public bool CanBeInstantiatedBy(Interface interfaceToAdd)
    {
        if(Interfaces.Contains(interfaceToAdd))
        {
            return true;
        }

        return BaseClass?.CanBeInstantiatedBy(interfaceToAdd) ?? false;
    }

    protected override bool CanInstantiate(SimulatedType objectType) => false;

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
            ToDto(cls.BaseClass)?.BaseClass ?? new ClassDto(1, "object", false, false, null, [], []),
            cls.Attributes.ConvertAll(SimulatedAttribute.ToDto),
            cls.Methods.ConvertAll(Method.ToDto)
        );
    }

    public static Class FromDto(ClassDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if(string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException("The 'Name' property cannot be null or empty.", nameof(dto));
        }

        Class? baseClass = null;
        if(dto.BaseClass != null)
        {
            baseClass = new Class(dto.BaseClass.Name, false, false, null);
        }

        return dto.Id == null
            ? new Class(dto.Name, dto.IsAbstract, dto.IsSealed, baseClass)
            : new Class(dto.Name, dto.IsAbstract, dto.IsSealed, baseClass) { Id = dto.Id.Value };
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

    #endregion
}
