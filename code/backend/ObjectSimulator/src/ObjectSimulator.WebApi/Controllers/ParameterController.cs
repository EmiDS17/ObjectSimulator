using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class ParameterController(IBaseService<ParameterDto> logic) : BaseController<ParameterDto>(logic)
{

}
