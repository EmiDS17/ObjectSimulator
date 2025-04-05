using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.Domain.ViewModels;

namespace ObjectSimulator.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClassController(ILogger logger) : Controller
{
    [HttpPost]
    public IActionResult Create([FromBody] Class cosmeticModel)
    {
        logger.LogDebug(1, cosmeticModel.ToString());
        return Created();
    }
}
