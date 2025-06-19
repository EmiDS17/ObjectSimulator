using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic;

public class NamespaceService(INamespaceRepository namespaceRepository) : INamespaceService
{
    public int CreateNamespace(AddNamespaceArgs args)
    {
        CheckNamespaceExistence(args);

        var parentNamespace = GetParentNamespace(args);

        var @namespace = new Namespace(args.NamespaceName, parentNamespace);
        namespaceRepository.Add(@namespace);

        return @namespace.Id;
    }

    private void CheckNamespaceExistence(AddNamespaceArgs args)
    {
        var existingNamespace = namespaceRepository.GetByName(args.NamespaceName);
        if(existingNamespace != null)
        {
            throw new InvalidResourceException($"A namespace with the name '{args.NamespaceName}' already exists.");
        }
    }

    private Namespace? GetParentNamespace(AddNamespaceArgs args)
    {
        if(String.IsNullOrWhiteSpace(args.ParentNamespaceName))
        {
            return null;
        }

        var parentNamespace = namespaceRepository.GetByName(args.ParentNamespaceName);
        if(parentNamespace == null)
        {
            throw new ResourceNotFoundException($"Parent namespace '{args.ParentNamespaceName}' not found.");
        }

        return parentNamespace;
    }
}
