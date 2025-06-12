using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class NamespacesController : BaseController
{
    private readonly INamespaceService _namespaceService;
    
    public NamespacesController(INamespaceService namespaceService)
    {
        _namespaceService = namespaceService;
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Create([FromBody] AddNamespaceArgs args)
    {
        var namespaceId = _namespaceService.CreateNamespace(args);
        return CreatedAtAction(nameof(Create), new { id = namespaceId }, namespaceId);
    }
}
