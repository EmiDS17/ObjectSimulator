using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class GenSimulatedTypeController(IBaseService<SimulatedTypeDto> logic) : BaseGenController<SimulatedTypeDto>(logic)
{

}
