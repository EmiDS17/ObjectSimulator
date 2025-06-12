using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic;

public class NamespaceService : INamespaceService
{
    private readonly INamespaceRepository _namespaceRepository;

    public NamespaceService(INamespaceRepository namespaceRepository)
    {
        _namespaceRepository = namespaceRepository;
    }
    
    public void CreateNamespace(AddNamespaceArgs args)
    {
        throw new NotImplementedException();
    }
}
