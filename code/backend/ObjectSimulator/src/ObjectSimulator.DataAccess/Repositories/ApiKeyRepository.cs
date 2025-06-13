using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Repositories;

public class ApiKeyRepository(ObjectSimulatorDbContext context) : IApiKeyRepository
{
    public async Task<ApiKey?> GetByKeyAsync(Guid key)
    {
        return await context.ApiKeys
            .FirstOrDefaultAsync(x => x.Key == key && x.IsActive);
    }

    public async Task<IEnumerable<ApiKey>> GetAllAsync()
    {
        return await context.ApiKeys.ToListAsync();
    }
}
