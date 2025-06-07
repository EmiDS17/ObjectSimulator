using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface ITransformerService
{
    GetTransformersDto GetAllTransformersNames();
}
