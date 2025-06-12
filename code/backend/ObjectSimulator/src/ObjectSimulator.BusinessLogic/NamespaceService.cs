using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Exceptions;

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
        CheckNamespaceExistence(args);

        var parentNamespace = args.ParentNamespaceName != null
            ? _namespaceRepository.GetByName(args.ParentNamespaceName)
            : null;
        if(args.ParentNamespaceName != null && parentNamespace == null)
        {
            throw new ResourceNotFoundException($"Parent namespace '{args.ParentNamespaceName}' not found.");
        }

        throw new NotImplementedException();
    }

    private void CheckNamespaceExistence(AddNamespaceArgs args)
    {
        var existingNamespace = _namespaceRepository.GetByName(args.NamespaceName);
        if(existingNamespace != null)
        {
            throw new InvalidResourceException($"A namespace with the name '{args.NamespaceName}' already exists.");
        }
    }
}
