using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class SimulatedAttributeController(IBaseService<AttributeDto> logic) : BaseController<AttributeDto>(logic)
{

}
