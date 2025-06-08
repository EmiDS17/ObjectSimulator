using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class InterfacesController(IInterfaceService interfaceService) : BaseController
{
    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    public IActionResult Create([FromBody] AddInterfaceArgs args)
    {
        var interfaceId = interfaceService.AddInterface(args);
        return CreatedAtAction(nameof(Create), new { id = interfaceId }, interfaceId);
    }
}
