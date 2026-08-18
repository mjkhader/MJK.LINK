using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Link.DataAccess.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DietPlansController : ControllerBase
    {
        private readonly IDietPlanRepository _dietPlanRepository;
        
        public DietPlansController(IDietPlanRepository dietPlanRepository)
        {
            _dietPlanRepository = dietPlanRepository;
        }

        [HttpGet("GetAllDietPlans")]
        public async Task<IActionResult> GetAllDietPlans()
        {
            var dietPlans = await _dietPlanRepository.GetAll();   

            return Ok(dietPlans);
        }

        [HttpGet("GetDietPlanById/{id}")]
        public async Task<IActionResult> GetDietPlanById(int id)
        {
            var dietPlan = await _dietPlanRepository.GetById(x => x.Id == id);
            if (dietPlan == null)
            {
                return NotFound();
            }
            return Ok(dietPlan);
        }
    }
}
