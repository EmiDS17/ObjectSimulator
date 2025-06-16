using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;

namespace ObjectSimulator.BusinessLogic;

public class ApiKeyService(IApiKeyRepository apiKeyRepository) : IApiKeyService
{
    public async Task<bool> ValidateApiKeyAsync(Guid apiKey)
    {
        _ = await apiKeyRepository.GetByKeyAsync(apiKey);
        _ = apiKey;
        return true;
    }
}
