using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using ObjectSimulator.BusinessLogic.Abstractions;
using ObjectSimulator.WebApi.Filters;

namespace ObjectSimulator.WebApi.Test.Filters;

[TestClass]
public class ApiKeyAuthFilterTest
{
    private readonly Mock<IApiKeyService> _apiKeyServiceMock;
    private readonly ApiKeyAuthFilter _filter;
    private readonly AuthorizationFilterContext _context;

    public ApiKeyAuthFilterTest()
    {
        _apiKeyServiceMock = new Mock<IApiKeyService>();
        _filter = new ApiKeyAuthFilter(_apiKeyServiceMock.Object);

        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ActionDescriptor());

        _context = new AuthorizationFilterContext(actionContext, []);
    }

    [TestMethod]
    public async Task OnAuthorizationAsync_MissingApiKey_ReturnsUnauthorized()
    {
        // Act
        await _filter.OnAuthorizationAsync(_context);

        // Assert
        _context.Result.Should().BeOfType<JsonResult>();
        var result = _context.Result as JsonResult;
        result?.StatusCode.Should().Be(401);
        result?.Value?.Equals(new { Message = "API Key is missing" });
    }

    [TestMethod]
    public async Task OnAuthorizationAsync_InvalidApiKeyFormat_ReturnsUnauthorized()
    {
        // Arrange
        _context.HttpContext.Request.Headers["X-Api-Key"] = "invalid-guid";

        // Act
        await _filter.OnAuthorizationAsync(_context);

        // Assert
        _context.Result.Should().BeOfType<JsonResult>();
        var result = _context.Result as JsonResult;
        result?.StatusCode.Should().Be(401);
        result?.Value?.Equals(new { Message = "Invalid API Key format" });
    }

    [TestMethod]
    public async Task OnAuthorizationAsync_InvalidApiKey_ReturnsUnauthorized()
    {
        // Arrange
        var apiKey = Guid.NewGuid();
        _context.HttpContext.Request.Headers["X-Api-Key"] = apiKey.ToString();
        _apiKeyServiceMock.Setup(x => x.ValidateApiKeyAsync(apiKey)).ReturnsAsync(false);

        // Act
        await _filter.OnAuthorizationAsync(_context);

        // Assert
        _context.Result.Should().BeOfType<JsonResult>();
        var result = _context.Result as JsonResult;
        result?.StatusCode.Should().Be(401);
        result?.Value?.Equals(new { Message = "Invalid API Key format" });
    }

    [TestMethod]
    public async Task OnAuthorizationAsync_ValidApiKey_DoesNotSetResult()
    {
        // Arrange
        var apiKey = Guid.NewGuid();
        _context.HttpContext.Request.Headers["X-Api-Key"] = apiKey.ToString();
        _apiKeyServiceMock.Setup(x => x.ValidateApiKeyAsync(apiKey)).ReturnsAsync(true);

        // Act
        await _filter.OnAuthorizationAsync(_context);

        // Assert
        _context.Result.Should().BeNull();
    }
}
