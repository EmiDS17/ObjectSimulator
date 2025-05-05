using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class GenMethodController(IBaseService<MethodDto> logic) : BaseGenController<MethodDto>(logic)
{

}
