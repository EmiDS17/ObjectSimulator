using Microsoft.AspNetCore.Mvc;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class ClassesController(IClassService ClassService,
    IMethodService MethodService) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(ClassListDto), StatusCodes.Status200OK)]
    public IActionResult GetAll() => Ok(ClassService.GetAllClasses());

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ClassDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Get(int id) => Ok(ClassService.GetClass(id));

    [HttpPost]
    [ProducesResponseType(typeof(ClassDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] ClassDto classData)
    {
        ClassDto createdClass = ClassService.CreateClass(classData);
        return CreatedAtAction(nameof(Get), new { id = createdClass.Id }, createdClass);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Update(int id, [FromBody] AddClassInitialDataArgs addClassInitialData)
    {
        ClassService.ModifyClass(id, addClassInitialData);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Delete(int id)
    {
        ClassService.DeleteClass(id);
        return NoContent();
    }

    [HttpDelete("{id}/methods/{methodId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Delete(int id, int methodId)
    {
        MethodService.RemoveMethod(id, methodId);
        return NoContent();
    }

    [HttpPost("{id}/methods")]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult CreateMethod(int id, [FromBody] AddMethodArgs methodsArgs)
    {
        var methodId = MethodService.AddMethod(id, methodsArgs);
        return CreatedAtAction(nameof(Get), new { Id = id }, methodId);
    }

    [HttpPost("{id}/methods/{methodId}/parameters")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult AddParameter(int id, int methodId, [FromBody] AddParameterArgs args)
    {
        _ = id;
        MethodService.AddParameter(methodId, args);
        return Created();
    }

    [HttpPost("{id}/methods/{methodId}/local-variables")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult AddLocalVariable(int id, int methodId, [FromBody] AddLocalVariableArgs args)
    {
        _ = id;
        MethodService.AddLocalVariable(methodId, args);
        return Created();
    }

    [HttpPost("{id}/methods/{methodId}/inner-methods")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult AddInnerMethodCall(int id, int methodId, [FromBody] AddInnerMethodCallArgs args)
    {
        MethodService.AddInnerMethodCall(id, methodId, args);
        return Created();
    }

    [HttpPost("{id}/execute")]
    [ProducesResponseType(typeof(ExecutedMethodResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult ExecuteMethod(int id, [FromBody] ExecuteMethodDto args)
    {
        var result = ClassService.ExecuteMethod(id, args);
        return Ok(result);
    }

    [HttpPost("{id}/interfaces")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult ImplementInterface(int id, [FromBody] ImplementInterfaceArgs args)
    {
        ClassService.ImplementInterface(id, args);
        return Ok();
    }

    [HttpDelete("{id}/interfaces/{interfaceId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult RemoveInterfaceImplementation(int id, int interfaceId)
    {
        ClassService.RemoveInterfaceImplementation(id, interfaceId);
        return NoContent();
    }
}
