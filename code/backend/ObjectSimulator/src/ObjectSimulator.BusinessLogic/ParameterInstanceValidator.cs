using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class ParameterInstanceValidator : IParameterInstanceValidator
{
    public void Validate(List<Parameter> parameters, List<ParameterInstance> parameterInstances)
    {
        if(parameters.Count != parameterInstances.Count)
        {
            throw new BusinessException("The amount of parameter instances does not match the amount of parameters.");
        }

        foreach(var parameter in parameters)
        {
            var instance = parameterInstances.FirstOrDefault(i => i.ParameterName == parameter.Name);
            if(instance is null)
            {
                throw new BusinessException($"Missing instance for parameter '{parameter.Name}'.");
            }

            if (!parameter.ReferenceType.CanBeInstantiatedBy(instance.InstanceType))
            {
                throw new BusinessException(
                    $"Parameter '{parameter.Name}' expects type '{parameter.ReferenceType.Name}', " +
                    $"but got '{instance.InstanceType.Name}'.");
            }
        }

        throw new NotImplementedException();
    }
}
