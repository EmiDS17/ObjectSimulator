using FluentAssertions;
using ObjectSimulator.WebApi.Controllers;

namespace ObjectSimulator.WebApi.Test;

[TestClass]
public class WeatherForecastControllerTest
{
    [TestMethod]
    public void GetWeather_OK()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = controller.Get();

        // Assert
        IEnumerable<WeatherForecast> weatherForecasts = result.ToList();
        weatherForecasts.Should().NotBeNull();
        weatherForecasts.Should().NotBeEmpty();
        weatherForecasts.Should().HaveCount(5);
    }
}
