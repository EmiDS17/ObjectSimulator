using Microsoft.AspNetCore.Mvc;

namespace ObjectSimulator.WebApi.Filters;

public class ApiKeyAuthAttribute : TypeFilterAttribute
{
    public ApiKeyAuthAttribute() : base(typeof(ApiKeyAuthFilter))
    {
    }
}
