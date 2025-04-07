using Microsoft.AspNetCore.Mvc;

namespace ObjectSimulator.WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    // private static readonly string[] Summaries = new[]
    // {
    //     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    // };

    [HttpGet]
    public IEnumerable<WeatherForecast> Get()
    {
        return [];
    }
}
