using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class TransformersController(ITransformersService transformerService) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(GetTransformersDto), StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(transformerService.GetAllTransformersNames());
}
