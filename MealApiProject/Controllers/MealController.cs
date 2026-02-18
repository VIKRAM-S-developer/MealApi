using Microsoft.AspNetCore.Mvc;
using MealApiProject.Services;

namespace MealApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MealController : ControllerBase
    {
        private readonly MealService _mealService;

        public MealController(MealService mealService)
        {
            _mealService = mealService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            string? name,
            string? letter,
            string? ingredient,
            string? area)
        {
            try
            {
                var result = await _mealService.SearchMeals(name, letter, ingredient, area);

                if (result == null)
                    return NotFound("No meals found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server error: {ex.Message}");
            }
        }
    }
}
