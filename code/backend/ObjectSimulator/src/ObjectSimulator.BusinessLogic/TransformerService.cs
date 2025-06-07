using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;

namespace ObjectSimulator.BusinessLogic;

public class TransformerService(ITransformerRepository transformerRepository) : ITransformerService
{
    public GetTransformersDto GetAllTransformersNames()
        => new([.. transformerRepository.GetAvailableTransformers().Select(t => new TransformerDto(t.GetName()))]);
}
