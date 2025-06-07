using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface ITransformersRepository
{
    List<AbstractTransformer> GetAvailableTransformers();

    AbstractTransformer? GetTransformerByName(string? transformerName);
}
