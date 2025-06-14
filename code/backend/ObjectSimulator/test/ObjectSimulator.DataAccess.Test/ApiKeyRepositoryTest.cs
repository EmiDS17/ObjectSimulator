using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class ApiKeyRepositoryTest
{
    private readonly DbContextOptions<ObjectSimulatorDbContext> _options;
    private readonly ObjectSimulatorDbContext _context;
    private readonly ApiKeyRepository _repository;

    public ApiKeyRepositoryTest()
    {
        _options = new DbContextOptionsBuilder<ObjectSimulatorDbContext>()
            .UseInMemoryDatabase(databaseName: $"ApiKeyRepositoryTest_{Guid.NewGuid()}")
            .Options;

        _context = new ObjectSimulatorDbContext(_options);
        _repository = new ApiKeyRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
    }

    [TestMethod]
    public async Task GetByKeyAsync_KeyExists_ReturnsApiKey()
    {
        // Arrange
        var apiKey = new ApiKey() { Key = Guid.NewGuid(), IsActive = true };
        _context.ApiKeys.Add(apiKey);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByKeyAsync(apiKey.Key);

        // Assert
        result.Should().NotBeNull();
        result.Key.Should().Be(apiKey.Key);
        result.IsActive.Should().BeTrue();
    }

    [TestMethod]
    public async Task GetByKeyAsync_KeyDoesNotExist_ReturnsNull()
    {
        // Arrange
        var nonExistentKey = Guid.NewGuid();

        // Act
        var result = await _repository.GetByKeyAsync(nonExistentKey);

        // Assert
        result.Should().BeNull();
    }

    [TestMethod]
    public async Task GetByKeyAsync_KeyExistsButInactive_ReturnsNull()
    {
        // Arrange
        var apiKey = new ApiKey() { Key = Guid.NewGuid(), IsActive = false };
        _context.ApiKeys.Add(apiKey);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByKeyAsync(apiKey.Key);

        // Assert
        result.Should().BeNull();
    }

    [TestMethod]
    public async Task GetAllAsync_ReturnsAllApiKeys()
    {
        // Arrange
        var apiKey1 = new ApiKey() { Key = Guid.NewGuid(), IsActive = true };
        var apiKey2 = new ApiKey() { Key = Guid.NewGuid(), IsActive = false };
        _context.ApiKeys.AddRange(apiKey1, apiKey2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }
}
