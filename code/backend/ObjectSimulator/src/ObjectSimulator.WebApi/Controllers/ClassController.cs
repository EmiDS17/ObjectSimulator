using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class SimulatedTypeController(IBaseService<SimulatedTypeDto> logic) : BaseController<SimulatedTypeDto>(logic)
{

}
