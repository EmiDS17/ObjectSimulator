using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class TypesController(ISimulatedTypeService simulatedTypeService) : BaseController
{
    [HttpPost("{id}/execute")]
    [ProducesResponseType(typeof(ExecutedMethodResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ExecuteMethod(int id, [FromBody] ExecuteMethodDto args)
    {
        var result = simulatedTypeService.ExecuteMethod(id, args);
        return Ok(result);
    }
}
