using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class GenParameterController(IBaseService<ParameterDto> logic) : BaseGenController<ParameterDto>(logic)
{

}
