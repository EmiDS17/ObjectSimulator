using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class ClassController(IBaseService<ClassDto> logic) : BaseController<ClassDto>(logic)
{

}
