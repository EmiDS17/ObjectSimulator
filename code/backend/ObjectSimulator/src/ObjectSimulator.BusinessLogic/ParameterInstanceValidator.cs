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

        throw new NotImplementedException();
    }
}
