using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodService
{
    public void AddParameter(AddParameterArgs args);
    public void AddLocalVariable(int methodId, string localVariableName, string simulatedTypeName);
}
