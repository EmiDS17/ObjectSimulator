using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Abstractions;

public interface IApiKeyRepository
{
    Task<ApiKey?> GetByKeyAsync(Guid key);

    Task<IEnumerable<ApiKey>> GetAllAsync();
}
