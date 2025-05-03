using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;

namespace ObjectSimulator.WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class BaseController<Dto>(IBaseService<Dto> logic) : ControllerBase where Dto : class
{
    [HttpGet]
    public virtual IActionResult Index()
    {
        IList<Dto> list = logic.GetAll();
        return Ok(list);
    }

    [HttpGet]
    [Route("{id}")]
    public virtual IActionResult Show(long id)
    {
        Dto item = logic.GetById(id);
        return Ok(item);
    }

    [HttpPost]
    public virtual IActionResult Create([FromBody] Dto createVm)
    {
        Dto? created = logic.Create(createVm);
        return Created("", created);
    }

    [HttpPut]
    public virtual IActionResult Update(long id, [FromBody] Dto updateVm)
    {
        Dto updated = logic.Update(updateVm);
        return updated == null ? NotFound(new { Message = "No encontrado" }) : Ok(updated);
    }

    [HttpDelete]
    [Route("{id}")]
    public virtual ActionResult Delete(long id)
    {
        return logic.Delete(id) ? NoContent() : NotFound();
    }

    [HttpDelete]
    public virtual ActionResult Delete([FromBody] Dto deleteVM)
    {
        return logic.Delete(deleteVM) ? NoContent() : NotFound();
    }
}
