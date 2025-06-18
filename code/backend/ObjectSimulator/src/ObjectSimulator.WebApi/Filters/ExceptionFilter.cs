using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ObjectSimulator.Domain.Exceptions;

namespace ObjectSimulator.WebApi.Filters;

[ExcludeFromCodeCoverage]
public class ExceptionFilter(ILogger<ExceptionFilter> logger) : IExceptionFilter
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

            #region added false to condition disable throwing in development

            /*
                        var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                        if(env != null && string.Equals(env, "Development", StringComparison.OrdinalIgnoreCase) && false)
                        {
                            throw;
                        }
            */

            #endregion

            if(e is BusinessException)
            {
                logger.LogError(e, e.Message);
                context.Result = new JsonResult(new { Message = e.Message }) { StatusCode = 400 };
            }
            else
            {
                logger.LogCritical(e, "Unhandled exception occurred in the API. Please check the logs for more details.");
                context.Result = new JsonResult(new { Message = "Unhandled exception occurred in the API. Please check the logs for more details." }) { StatusCode = 500 };
            }
        }
    }
}
