using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodService
{
    public void AddParameter(int methodId, AddParameterArgs args);
    public void AddLocalVariable(int methodId, AddLocalVariableArgs args);
}
