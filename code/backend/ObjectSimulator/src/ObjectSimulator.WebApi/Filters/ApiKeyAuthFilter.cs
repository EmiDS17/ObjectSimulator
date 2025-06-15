using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ObjectSimulator.BusinessLogic.Abstractions;

namespace ObjectSimulator.WebApi.Filters;

public class ApiKeyAuthFilter(IApiKeyService apiKeyService) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        _ = apiKeyService;
        context.Result = await Task.FromResult(new NoContentResult());
    }
}
