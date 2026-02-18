using System.Net.Http;
using System.Threading.Tasks;

namespace MealApiProject.Services
{
    public class MealService
    {
        private readonly HttpClient _httpClient;

        public MealService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
        }

        public async Task<string?> SearchMeals(
            string? name,
            string? letter,
            string? ingredient,
            string? area)
        {
            string baseUrl = "https://www.themealdb.com/api/json/v1/1/";
            string endpoint = "";

            if (!string.IsNullOrEmpty(name))
                endpoint = $"search.php?s={name}";
            else if (!string.IsNullOrEmpty(letter))
                endpoint = $"search.php?f={letter}";
            else if (!string.IsNullOrEmpty(ingredient))
                endpoint = $"filter.php?i={ingredient}";
            else if (!string.IsNullOrEmpty(area))
                endpoint = $"filter.php?a={area}";
            else
                return null;
            var response = await _httpClient.GetAsync(baseUrl + endpoint);
            if (!response.IsSuccessStatusCode)
                return null;
            return await response.Content.ReadAsStringAsync();
        }
    }
}
