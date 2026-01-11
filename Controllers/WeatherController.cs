using Microsoft.AspNetCore.Mvc;
using Assignment.Models;
using Assignment.Services;

namespace Assignment.Controllers;

public class WeatherController : Controller {
    private readonly WeatherService _service;
    public WeatherController(WeatherService service) => _service = service;

    public IActionResult Search() => View();


    public async Task<JsonResult> FetchWeather(string city) {
        string key = "b059b2fe703cc263f928b234dd7da311";
        using var client = new HttpClient();
        var json = await client.GetStringAsync($"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={key}&units=metric");
        return Json(json);
    }

    [HttpPost]
    public IActionResult SaveToDb([FromBody] WeatherResponse data) {
        var log = new WeatherLog {
            CityName = data.Name,
            Humidity = data.Main.Humidity,
            TempMin = data.Main.Temp_Min,
            TempMax = data.Main.Temp_Max
        };
        _service.SaveWeather(log);
        return Ok();
    }

    public IActionResult History() => View(_service.GetAllLogs());

    [HttpPost]
public IActionResult UpdateBulk([FromBody] List<WeatherLog> updates) {
    var user = HttpContext.Session.GetString("UserName") ?? "Admin";
    _service.BulkUpdate(updates, user); 
    return Ok();
}
}