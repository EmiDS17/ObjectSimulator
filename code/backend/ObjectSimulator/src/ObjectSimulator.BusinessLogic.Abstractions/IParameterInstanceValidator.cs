using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IParameterInstanceValidator
{
    public void Validate(List<Parameter> parameters, List<ParameterInstance> parameterInstances);
}
