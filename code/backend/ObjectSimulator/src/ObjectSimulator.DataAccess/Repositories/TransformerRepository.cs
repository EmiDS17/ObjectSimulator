using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class TransformerRepository : ITransformerRepository
{
    public List<AbstractTransformer> GetAvailableTransformers()
    {
        List<AbstractTransformer> availableTransformers = [];

        return availableTransformers;
    }
}
