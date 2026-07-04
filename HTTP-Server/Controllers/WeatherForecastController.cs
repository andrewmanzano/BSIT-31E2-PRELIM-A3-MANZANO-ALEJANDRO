using Microsoft.AspNetCore.Mvc;

namespace HTTP_Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok();
        }

        [HttpPost]
        public IActionResult Post([FromBody] WeatherForecast forecast)
        {
            return Ok();
        }


        [HttpPut("id")]
        public IActionResult Put([FromBody] WeatherForecast forecast)
        {
            return Ok();
        }
        [HttpDelete(Name = "GetWeatherForecast")]
        public IActionResult Delete(int id)
        {
            return Ok();
        }

    }
}
