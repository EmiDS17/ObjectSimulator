using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodConstructionHelper
{
    public void AddParameters(Method method, List<AddParameterArgs> args);
    public void AddLocalVariables(Method method, List<AddLocalVariableArgs> args);
    public void AddInnerMethodCalls(Class @class, Method method, List<AddInnerMethodCallArgs> args);
}
