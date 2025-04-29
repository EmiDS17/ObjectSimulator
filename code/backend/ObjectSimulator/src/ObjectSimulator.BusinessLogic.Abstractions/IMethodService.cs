namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IMethodService
{
    public void AddParameter(int methodId, string parameterName, string simulatedTypeName);
}
