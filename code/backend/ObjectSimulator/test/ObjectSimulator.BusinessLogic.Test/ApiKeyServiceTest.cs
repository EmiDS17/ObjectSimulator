using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class ApiKeyServiceTest
{
    private readonly Mock<IApiKeyRepository> _apiKeyRepositoryMock;
    private readonly IApiKeyService _apiKeyService;

    public ApiKeyServiceTest()
    {
        _apiKeyRepositoryMock = new Mock<IApiKeyRepository>();
        _apiKeyService = new ApiKeyService(_apiKeyRepositoryMock.Object);
    }

    [TestMethod]
    public async Task ValidateApiKeyAsync_KeyExists_ReturnsTrue()
    {
        // Arrange
        var apiKey = Guid.NewGuid();
        var apiKeyEntity = new ApiKey() { Key = apiKey, IsActive = true };
        _apiKeyRepositoryMock.Setup(x => x.GetByKeyAsync(apiKey)).ReturnsAsync(apiKeyEntity);

        // Act
        var result = await _apiKeyService.ValidateApiKeyAsync(apiKey);

        // Assert
        result.Should().BeTrue();
        _apiKeyRepositoryMock.Verify(x => x.GetByKeyAsync(apiKey), Times.Once);
    }

    [TestMethod]
    public async Task ValidateApiKeyAsync_KeyDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var apiKey = Guid.NewGuid();
        _apiKeyRepositoryMock.Setup(x => x.GetByKeyAsync(apiKey)).ReturnsAsync((ApiKey)null);

        // Act
        var result = await _apiKeyService.ValidateApiKeyAsync(apiKey);

        // Assert
        result.Should().BeFalse();
        _apiKeyRepositoryMock.Verify(x => x.GetByKeyAsync(apiKey), Times.Once);
    }
}
