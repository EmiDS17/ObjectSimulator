using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface ITransformerRepository
{
    List<AbstractTransformer> GetAvailableTransformers();

    AbstractTransformer? GetTransformerByName(string? transformerName);
}
