using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic;

public class ApiKeyService(IApiKeyRepository apiKeyRepository) : IApiKeyService
{
    public Task<bool> ValidateApiKeyAsync(Guid apiKey)
    {
        _ = apiKeyRepository;
        _ = apiKey;
        return Task.FromResult(true);
    }
}
