using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NutritionistsController : ControllerBase
    {
        private readonly INutritionistRepository _nutritionistRepository;
        public NutritionistsController(INutritionistRepository nutritionistRepository)
        {
            _nutritionistRepository = nutritionistRepository;
        }

        [HttpGet("GetNutritionists")]
        public async Task<IActionResult> GetNutritionists()
        {
            var nutritionists = await _nutritionistRepository.GetAll();
            return Ok(nutritionists);
        }
        [HttpGet("GetNutritionistById")]
        public async Task<IActionResult> GetNutritionistById(int id)
        {
            var nutritionist = await _nutritionistRepository.GetById(x => x.Id == id);
            if (nutritionist == null)
            {
                return NotFound();
            }
            return Ok(nutritionist);
        }

        
    }
}
