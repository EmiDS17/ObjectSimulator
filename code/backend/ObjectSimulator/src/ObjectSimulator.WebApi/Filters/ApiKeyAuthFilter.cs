using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ObjectSimulator.BusinessLogic.Abstractions;

namespace ObjectSimulator.WebApi.Filters;

public class ApiKeyAuthFilter(IApiKeyService apiKeyService) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        _ = apiKeyService;
        if(!context.HttpContext.Request.Headers.TryGetValue("Api-Key", out var extractedApiKey))
        {
            context.Result = await Task.FromResult(new JsonResult(new { Message = "API Key is missing" }) { StatusCode = 401 });
        }
        _ = extractedApiKey;
    }
}
