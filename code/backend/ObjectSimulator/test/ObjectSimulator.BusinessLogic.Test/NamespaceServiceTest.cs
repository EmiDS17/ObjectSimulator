using FluentAssertions;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.BusinessLogic.Test;

[TestClass]
public class NamespaceServiceTest
{
    private INamespaceService _namespaceService = null!;
    private Mock<INamespaceRepository> _namespaceRepositoryMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _namespaceRepositoryMock = new Mock<INamespaceRepository>(MockBehavior.Strict);
        _namespaceService = new NamespaceService(_namespaceRepositoryMock.Object);
    }

    [TestMethod]
    public void CreateNamespace_WhenNamespaceAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var args = new AddNamespaceArgs("TestNamespace");

        _namespaceRepositoryMock
            .Setup(repo => repo.GetByName(args.NamespaceName))
            .Returns(new Namespace(args.NamespaceName)).Verifiable();

        // Act
        var action = () => _namespaceService.CreateNamespace(args);

        // Assert
        action.Should().Throw<InvalidResourceException>()
            .WithMessage($"A namespace with the name '{args.NamespaceName}' already exists.");
        _namespaceRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateNamespace_WhenParentNamespaceNotFound_ShouldThrowException()
    {
        // Arrange
        var args = new AddNamespaceArgs("TestNamespace", "NonExistentParent");

        _namespaceRepositoryMock
            .Setup(repo => repo.GetByName(args.NamespaceName))
            .Returns((Namespace?)null).Verifiable();

        _namespaceRepositoryMock
            .Setup(repo => repo.GetByName(args.ParentNamespaceName!))
            .Returns((Namespace?)null).Verifiable();

        // Act
        var action = () => _namespaceService.CreateNamespace(args);

        // Assert
        action.Should().Throw<ResourceNotFoundException>()
            .WithMessage($"Parent namespace '{args.ParentNamespaceName}' not found.");
        _namespaceRepositoryMock.VerifyAll();
    }

    [TestMethod]
    public void CreateNamespace_WhenValidArgs_ShouldCreateNamespace()
    {
        // Arrange
        var args = new AddNamespaceArgs("TestNamespace", "ParentNamespace");

        var parentNamespace = new Namespace("ParentNamespace");

        _namespaceRepositoryMock
            .Setup(repo => repo.GetByName(args.NamespaceName))
            .Returns((Namespace?)null).Verifiable();

        _namespaceRepositoryMock
            .Setup(repo => repo.GetByName(args.ParentNamespaceName!))
            .Returns(parentNamespace).Verifiable();

        _namespaceRepositoryMock
            .Setup(repo =>
                repo.Add(It.Is<Namespace>(ns => ns.Name == args.NamespaceName && ns.Parent == parentNamespace)))
            .Verifiable();

        // Act
        Action action = () => _namespaceService.CreateNamespace(args);

        // Assert
        action.Should().NotThrow();
        _namespaceRepositoryMock.VerifyAll();
    }
}
