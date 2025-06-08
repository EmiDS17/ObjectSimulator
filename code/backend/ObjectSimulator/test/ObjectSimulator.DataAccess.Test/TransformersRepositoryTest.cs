using FluentAssertions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.DataAccess.Test;

[TestClass]
public class TransfomersRepositoryTest
{
    private ITransformersRepository _transformersRepository = null!;

    [TestInitialize]
    public void Setup()
    {
        _transformersRepository = new TransformersRepository();
    }

    [TestMethod]
    public void TransfomersRepository_GetAvailableTransformers_ShouldGetTransformers_Ok()
    {
        // Arrange
        var transformers = TestData.TransformerRepositoryTestData.GetTransformers();

        // Act
        var result = _transformersRepository.GetAvailableTransformers();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeOfType<List<AbstractTransformer?>>();
        result.Select(t => t.GetName()).Should().BeEquivalentTo(transformers.Select(t => t.GetName()));
    }

    [TestMethod]
    public void TransfomersRepository_GetTransformerByName_ShouldGetNamesOk()
    {
        // Arrange
        var transformer = TestData.TransformerRepositoryTestData.GetTransformers()[1];

        // Act
        var result = _transformersRepository.GetTransformerByName("HTML Transformer");

        // Assert
        result.Should().NotBeNull();
        result.GetName().Should().Be(transformer.GetName());
    }
}
