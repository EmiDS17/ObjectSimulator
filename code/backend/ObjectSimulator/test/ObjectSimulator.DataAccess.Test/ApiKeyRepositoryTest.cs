using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess.Repositories;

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
}
