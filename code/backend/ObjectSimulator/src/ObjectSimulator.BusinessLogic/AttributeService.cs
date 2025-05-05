using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.BusinessLogic.Abstractions.DTOS;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic;

public class AttributeService : IAttributeService
{
    private readonly IAttributeRepository _attributeRepository;
    private readonly IClassRepository _classRepository;
    private readonly IAccessTypeRepository _accessTypeRepository;
    
    public AttributeService(IAttributeRepository attributeRepository, IClassRepository classRepository, IAccessTypeRepository accessTypeRepository)
    {
        _attributeRepository = attributeRepository;
        _classRepository = classRepository;
        _accessTypeRepository = accessTypeRepository;
    }
    
    public void CreateAttribute(string className, ClassAttributeDto attribute)
    {
        var clase = _classRepository.GetByName(className);
        if (clase == null)
        {
            throw new NullReferenceException("Class not found.");
        }

        var accessType = _accessTypeRepository.GetAccessType(attribute.AccessType);
        if (accessType == null)
        {
            throw new NullReferenceException("Access type not found.");
        }

        if(string.IsNullOrEmpty(attribute.Name))
        {
            throw new ArgumentException("Attribute name cannot be null or empty.");
        }
        
        var simulatedType = _classRepository.GetByName(attribute.SimulatedType);
        
        if (simulatedType == null)
        {
            throw new NullReferenceException("Attribute type not found.");
        }
        
        var simulatedAttribute = new SimulatedAttribute(attribute.Name!, simulatedType, accessType);
        
        _attributeRepository.Add(simulatedAttribute);
        
        clase.Attributes.Add(simulatedAttribute);
        
        _classRepository.Update(clase);
        
    }
    
    public void DeleteAttribute(int attributeId)
    {
        if(!_attributeRepository.Exists(attributeId))
        {
            throw new NullReferenceException("Attribute not found.");
        }
        var clase =_classRepository.GetByAttributeId(attributeId);
        if(_classRepository.IsBeingUsed(clase.Name))
        {
            throw new Exception("Cannot delete an attribute if its class is being used.");
        }
        
        _attributeRepository.Delete(attributeId);
    }
    
    public void ModifyAttribute(ClassAttributeDto attribute)
    {
        var oldAttribute =_attributeRepository.GetById(attribute.Id);
        if(oldAttribute == null)
        {
            throw new NullReferenceException("Attribute not found.");
        }
        
        var clase =_classRepository.GetByAttributeId(attribute.Id);
        
        if(_classRepository.IsBeingUsed(clase.Name))
        {
            throw new Exception("Cannot Modify an attribute if its class is being used.");
        }
        
        
        var newSimulatedType = _classRepository.GetByName(attribute.SimulatedType);
        
        if (newSimulatedType == null)
        {
            throw new NullReferenceException("Attribute type not found.");
        }
        var newAccessType = _accessTypeRepository.GetAccessType(attribute.AccessType);
        
        if (newAccessType == null)
        {
            throw new NullReferenceException("Access type not found.");
        }
        
        if(string.IsNullOrEmpty(attribute.Name))
        {
            throw new ArgumentException("Attribute name cannot be null or empty.");
        }
        
        
        oldAttribute.Name = attribute.Name;
        oldAttribute.SimulatedType = newSimulatedType;
        oldAttribute.AccessType = newAccessType;
        
        _attributeRepository.Update(oldAttribute);
    }
    
}
