using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface INamespaceService
{
    public void CreateNamespace(AddNamespaceArgs args);
}
