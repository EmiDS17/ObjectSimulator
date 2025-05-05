using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.WebApi.Controllers;

public class GenSimulatedAttributeController(IBaseService<AttributeDto> logic) : BaseGenController<AttributeDto>(logic)
{

}
