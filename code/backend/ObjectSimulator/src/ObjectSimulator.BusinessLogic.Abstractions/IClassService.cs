using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IClassService
{
    public void RemoveMethod(int classId, int methodId);
    public void AddInnerMethodCall(int classId, int methodId, AddInnerMethodCallArgs args);
}
