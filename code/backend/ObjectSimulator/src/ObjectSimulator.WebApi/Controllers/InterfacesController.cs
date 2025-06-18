using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class InterfacesController(IInterfaceService interfaceService) : BaseController
{
    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Create([FromBody] AddInterfaceArgs args)
    {
        var interfaceId = interfaceService.AddInterface(args);
        return CreatedAtAction(nameof(Create), new { id = interfaceId }, interfaceId);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Delete(int id)
    {
        interfaceService.RemoveInterface(id);
        return NoContent();
    }

    [HttpGet]
    [ProducesResponseType(typeof(InterfaceListDto), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var interfaces = interfaceService.GetAllInterfaces();
        return Ok(interfaces);
    }
}
