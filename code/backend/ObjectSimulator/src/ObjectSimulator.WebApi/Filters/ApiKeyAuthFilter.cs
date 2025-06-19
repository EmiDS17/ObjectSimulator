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
            context.Result = await Task.FromResult(new JsonResult(new { Message = "API Key ausente" }) { StatusCode = 401 });
        }
        else if(!Guid.TryParse(extractedApiKey, out var apiKeyValue))
        {
            context.Result = new JsonResult(new { Message = "Formato de API Key invalido" }) { StatusCode = 401 };
        }
        else
        {
            if(!await apiKeyService.ValidateApiKeyAsync(apiKeyValue))
            {
                context.Result = new JsonResult(new { Message = "API Key Invalida" }) { StatusCode = 401 };
            }
        }
    }
}
