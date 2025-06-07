using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface ITransformersService
{
    GetTransformersDto GetAllTransformersNames();
}
