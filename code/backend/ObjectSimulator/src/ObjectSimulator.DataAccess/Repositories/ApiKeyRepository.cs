using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class ApiKeyRepository(ObjectSimulatorDbContext context) : IApiKeyRepository
{
    public Task<ApiKey?> GetByKeyAsync(Guid key)
    {
        _ = context;
        return Task<ApiKey?>.FromResult<ApiKey?>(null);
    }

    public Task<IEnumerable<ApiKey>> GetAllAsync()
    {
        _ = context;
        return Task.FromResult<IEnumerable<ApiKey>>(Array.Empty<ApiKey>());
    }
}
