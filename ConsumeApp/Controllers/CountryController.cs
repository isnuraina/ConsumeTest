using ConsumeApp.Models.Country;
using Microsoft.AspNetCore.Mvc;

namespace ConsumeApp.Controllers
{
    [Area("Admin")]
    public class CountryController : Controller
    {
        private readonly HttpClient _httpClient;

        public CountryController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task< IActionResult> Index()
        {
            var countries = await _httpClient.GetFromJsonAsync<List<Country>>("https://localhost:7082/api/Country/GetAll");
            return View(countries);
        }
    }
}
