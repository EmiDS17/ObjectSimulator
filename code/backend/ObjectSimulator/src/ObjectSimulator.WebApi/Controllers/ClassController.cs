using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class ClassController(IClassService ClassService) : BaseController
{
    [HttpPost]
    public IActionResult Create([FromBody] ClassDto classData)
    {
        return CreatedAtAction("Get", new { id = 1 }, new ClassDto(1, "Class1", false, false, null, [], []));
    }
}
