using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class ClassController(IClassService ClassService) : BaseController
{
    [HttpPost]
    [Consumes(typeof(ClassDto), "application/json")]
    [ProducesResponseType(typeof(ClassDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] ClassDto classData)
    {
        if(classData == null)
        {
            return BadRequest("Invalid class data.");
        }
        ClassDto createdClass = ClassService.CreateClass(classData);
        return CreatedAtAction("Get", new { id = createdClass.Id }, createdClass);
    }
}
