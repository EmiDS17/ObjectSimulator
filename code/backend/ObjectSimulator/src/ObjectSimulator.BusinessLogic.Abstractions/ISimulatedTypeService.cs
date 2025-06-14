using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface ISimulatedTypeService
{
    public ExecutedMethodResultDto ExecuteMethod(int referenceId, ExecuteMethodDto args);
}
