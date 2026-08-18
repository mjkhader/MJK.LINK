using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealsController : ControllerBase
    {
        private readonly IMealRepository _mealRepository; 

        public MealsController(IMealRepository mealRepository)
        {
            _mealRepository = mealRepository;
        }

        [HttpGet("GetMeals")]
        public async Task<IActionResult> GetMeals()
        {
            var meals = await _mealRepository.GetAll();
            return Ok(meals);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetMealById(int id)
        {
            var meal = await _mealRepository.GetById(x => x.Id == id);
            if (meal == null)
            {
                return NotFound();
            }
            return Ok(meal);
        }
    }
}
