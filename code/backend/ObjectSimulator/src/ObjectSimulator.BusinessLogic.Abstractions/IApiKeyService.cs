namespace ObjectSimulator.BusinessLogic.Abstractions;

public interface IApiKeyService
{
    Task<bool> ValidateApiKeyAsync(Guid apiKey);
}
