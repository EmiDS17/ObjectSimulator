using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class AttributeService(
    IAttributeRepository attributeRepository,
    IClassRepository classRepository,
    IAccessTypeRepository accessTypeRepository,
    ISimulatedTypeRepository simulatedTypeRepository)
    : IAttributeService
{
    public void CreateAttribute(int classId, AddAttributeArgs attribute)
    {
        var clase = classRepository.GetById(classId);
        if(clase == null)
        {
            throw new ResourceNotFoundException("Class not found.");
        }

        var accessType = accessTypeRepository.GetAccessById(attribute.AccessType);
        if(accessType == null)
        {
            throw new ResourceNotFoundException("Access type not found.");
        }

        if(string.IsNullOrEmpty(attribute.Name))
        {
            throw new ArgumentException("Attribute name cannot be null or empty.");
        }

        var referenceType = simulatedTypeRepository.GetByName(attribute.ReferenceType);

        if(referenceType == null)
        {
            throw new ResourceNotFoundException("Attribute type not found.");
        }

        var instanceType = simulatedTypeRepository.GetByName(attribute.InstanceType);
        if(instanceType == null)
        {
            throw new ResourceNotFoundException("Instance type not found.");
        }

        var simulatedAttribute =
            new SimulatedAttribute(attribute.Name, attribute.IsStatic, accessType, referenceType, instanceType);

        clase.AddAttribute(simulatedAttribute);

        attributeRepository.Add(simulatedAttribute);

        classRepository.Update(clase);
    }

    public void DeleteAttribute(int attributeId)
    {
        var attribute = attributeRepository.GetById(attributeId);
        if(attribute == null)
        {
            throw new ResourceNotFoundException("Attribute not found.");
        }

        var clase = classRepository.GetByAttributeId(attributeId);

        if(attributeRepository.IsBeingUsed(clase!.Id, attribute.Name))
        {
            throw new BusinessException("Cannot delete an attribute if it is being used.");
        }

        if(classRepository.IsBeingUsed(clase!.Id))
        {
            throw new BusinessException("Cannot delete an attribute if its class is being used.");
        }

        attributeRepository.Delete(attribute);
    }

    public void ModifyAttribute(AddAttributeArgs attribute)
    {
        var oldAttribute = attributeRepository.GetById(attribute.Id);
        if(oldAttribute == null)
        {
            throw new ResourceNotFoundException("Attribute not found.");
        }

        var clase = classRepository.GetByAttributeId(attribute.Id);

        if(attributeRepository.IsBeingUsed(clase!.Id, oldAttribute.Name))
        {
            throw new BusinessException("Cannot modify an attribute if it is being used.");
        }

        if(classRepository.IsBeingUsed(clase!.Id))
        {
            throw new BusinessException("Cannot Modify an attribute if its class is being used.");
        }


        var newReferenceType = simulatedTypeRepository.GetByName(attribute.ReferenceType);

        if(newReferenceType == null)
        {
            throw new ResourceNotFoundException("Attribute type not found.");
        }

        var newInstanceType = simulatedTypeRepository.GetByName(attribute.InstanceType);
        if(newInstanceType == null)
        {
            throw new ResourceNotFoundException("Instance type not found.");
        }

        var newAccessType = accessTypeRepository.GetAccessById(attribute.AccessType);

        if(newAccessType == null)
        {
            throw new ResourceNotFoundException("Access type not found.");
        }

        if(string.IsNullOrEmpty(attribute.Name))
        {
            throw new ArgumentException("Attribute name cannot be null or empty.");
        }


        oldAttribute.Name = attribute.Name;
        oldAttribute.IsStatic = attribute.IsStatic;
        oldAttribute.ReferenceType = newReferenceType;
        oldAttribute.InstanceType = newInstanceType;
        oldAttribute.AccessType = newAccessType;

        if(!oldAttribute.InstanceType.CanBeInstantiatedBy(oldAttribute.ReferenceType))
        {
            throw new BusinessException(
                $"The instance type '{oldAttribute.InstanceType.Name}' cannot be instantiated by the reference type '{oldAttribute.ReferenceType.Name}'.");
        }

        attributeRepository.Update(oldAttribute);
    }
}
