using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;

namespace ObjectSimulator.WebApi.Controllers;

public class TransformersController(ITransformerService transformerService) : BaseController
{
    public IActionResult GetAll() => Ok(transformerService.GetAllTransformersNames());
}
