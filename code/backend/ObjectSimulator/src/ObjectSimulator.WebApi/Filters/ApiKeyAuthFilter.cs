using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ObjectSimulator.BusinessLogic.Abstractions;

namespace ObjectSimulator.WebApi.Filters;

public class ApiKeyAuthFilter(IApiKeyService apiKeyService) : IAsyncAuthorizationFilter
{
    private const string API_KEY_HEADER_NAME = "X-Api-Key";

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        _ = apiKeyService;
        if(!context.HttpContext.Request.Headers.TryGetValue(API_KEY_HEADER_NAME, out var extractedApiKey))
        {
            context.Result = await Task.FromResult(new JsonResult(new { Message = "API Key is missing" }) { StatusCode = 401 });
        }
        else if(!Guid.TryParse(extractedApiKey, out var apiKeyValue))
        {
            context.Result = new JsonResult(new { Message = "Invalid API Key format" }) { StatusCode = 401 };
        }
        else
        {
            var isValid = await apiKeyService.ValidateApiKeyAsync(apiKeyValue);
            if(!isValid)
            {
                context.Result = new JsonResult(new { Message = "Invalid API Key" }) { StatusCode = 401 };
            }
        }
    }
}
