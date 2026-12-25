using DOAN_CLOUND.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DOAN_CLOUND.Controllers
{
    public class WeatherController(IHttpClientFactory http, Lang lang) : Controller
    {
        public async Task<ActionResult> GetWeather(double latitude, double longitude)
        {
            string latitude_str = latitude.ToString();
            string longitude_str = longitude.ToString();
            latitude_str = latitude_str.Replace(',', '.');
            longitude_str = longitude_str.Replace(',', '.');
            string baseUrl = "https://api.open-meteo.com/v1/forecast";
            string parameters = $"?latitude={latitude_str}&longitude={longitude_str}&hourly=temperature_2m,precipitation_probability";
            string url = $"{baseUrl}{parameters}";

            try
            {
                HttpResponseMessage response = await http.CreateClient("weather").GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    var weatherData = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                    return View(weatherData);
                }
                else
                {
                    return Content(lang["Không thể lấy dữ liệu thời tiết. Vui lòng thử lại sau."]);
                }
            }
            catch (Exception)
            {
                return Content(lang["Không thể lấy dữ liệu thời tiết. Vui lòng thử lại sau."]);
            }
        }
    }
}