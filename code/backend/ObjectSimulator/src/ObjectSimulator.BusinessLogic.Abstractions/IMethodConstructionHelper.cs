using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodConstructionHelper
{
    public void AddParametersToMethod(Method method, List<AddParameterArgs> args);
}
