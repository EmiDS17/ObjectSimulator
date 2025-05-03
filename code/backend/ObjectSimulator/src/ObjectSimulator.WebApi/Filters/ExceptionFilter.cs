using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.WebApi.Filters;

[ExcludeFromCodeCoverage]
[AttributeUsage(AttributeTargets.All)]
public class ExceptionFilterAttribute(ILogger<ExceptionFilterAttribute> logger) : Attribute, IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        try
        {
            throw context.Exception;
        }
        catch(ResourceNotFoundException e)
        {
            context.Result = new JsonResult(new { Message = e.Message }) { StatusCode = 404 };
        }
        catch(InvalidResourceException e)
        {
            context.Result = new JsonResult(new { Message = e.Message }) { StatusCode = 400 };
        }
        catch(FormatException)
        {
            context.Result = new JsonResult(new { Message = "Invalid token format" }) { StatusCode = 400 };
        }
        catch(Exception e)
        {
            context.Result = new JsonResult(new { Message = e.Message }) { StatusCode = 500 };

            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if(env != null && string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase))
            {
                throw;
            }

            if(e is BusinessException)
            {
                logger.LogError(e, e.Message);
                context.Result = new JsonResult(new { Message = e.Message }) { StatusCode = 500 };
            }
            else
            {
                logger.LogCritical(e, "Error desconocido");
                context.Result = new JsonResult("Error desconocido") { StatusCode = 500 };
            }
        }
    }
}
