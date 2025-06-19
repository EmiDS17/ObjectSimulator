using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface INamespaceService
{
    public int CreateNamespace(AddNamespaceArgs args);
}
