using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class GenClassController(IBaseService<ClassDto> logic) : BaseGenController<ClassDto>(logic)
{

}
