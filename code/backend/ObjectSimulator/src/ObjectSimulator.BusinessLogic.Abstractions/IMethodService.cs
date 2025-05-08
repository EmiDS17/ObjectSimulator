using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodService
{
    public int AddMethod(int classId, AddMethodArgs args);

    public void RemoveMethod(int classId, int methodId);

    public void AddParameter(int methodId, AddParameterArgs args);

    public void AddLocalVariable(int methodId, AddLocalVariableArgs args);

    public void AddInnerMethodCall(int classId, int methodId, AddInnerMethodCallArgs args);
}
