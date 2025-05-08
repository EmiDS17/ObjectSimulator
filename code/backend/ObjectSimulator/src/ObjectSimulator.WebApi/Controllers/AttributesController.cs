using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos.ClassServiceDTOs;

namespace ObjectSimulator.WebApi.Controllers;

public class AttributesController(IAttributeService AttributeService) : BaseController
{
    public IActionResult CreateAttribute([FromQuery] int classId, [FromBody] ClassAttributeDto attribute)
    {
        AttributeService.CreateAttribute(classId, attribute);
        return Created();
    }
}
