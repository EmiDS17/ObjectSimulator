using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class NamespaceService : INamespaceService
{
    private readonly INamespaceRepository _namespaceRepository;

    public NamespaceService(INamespaceRepository namespaceRepository)
    {
        _namespaceRepository = namespaceRepository;
    }

    public int CreateNamespace(AddNamespaceArgs args)
    {
        CheckNamespaceExistence(args);

        var parentNamespace = GetParentNamespace(args);

        var @namespace = new Namespace(args.NamespaceName, parentNamespace);
        _namespaceRepository.Add(@namespace);

        return @namespace.Id;
    }

    private void CheckNamespaceExistence(AddNamespaceArgs args)
    {
        var existingNamespace = _namespaceRepository.GetByName(args.NamespaceName);
        if(existingNamespace != null)
        {
            throw new InvalidResourceException($"A namespace with the name '{args.NamespaceName}' already exists.");
        }
    }

    private Namespace? GetParentNamespace(AddNamespaceArgs args)
    {
        if(args.ParentNamespaceName == null)
        {
            return null;
        }

        var parentNamespace = _namespaceRepository.GetByName(args.ParentNamespaceName);
        if(parentNamespace == null)
        {
            throw new ResourceNotFoundException($"Parent namespace '{args.ParentNamespaceName}' not found.");
        }

        return parentNamespace;
    }
}
