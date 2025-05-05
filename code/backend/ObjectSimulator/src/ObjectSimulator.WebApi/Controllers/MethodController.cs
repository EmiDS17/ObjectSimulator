using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class MethodController(IBaseService<MethodDto> logic) : BaseController<MethodDto>(logic)
{

}
