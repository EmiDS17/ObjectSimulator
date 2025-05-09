using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

namespace ObjectSimulator.WebApi.Controllers;

public class AttributesController(IAttributeService AttributeService) : BaseController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult CreateAttribute([FromQuery] int classId, [FromBody] ClassAttributeDto attribute)
    {
        AttributeService.CreateAttribute(classId, attribute);
        return Created();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteAttribute(int id)
    {
        AttributeService.DeleteAttribute(id);
        return NoContent();
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult ModifyAttribute([FromBody] ClassAttributeDto attribute)
    {
        AttributeService.ModifyAttribute(attribute);
        return NoContent();
    }
}
