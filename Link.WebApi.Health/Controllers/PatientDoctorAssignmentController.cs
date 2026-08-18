using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientNutritionistController : ControllerBase
    {
        private readonly IPatientNutritionistRepository _patientNutritionistRepository;
        public PatientNutritionistController(IPatientNutritionistRepository patientNutritionistRepository)
        {
            _patientNutritionistRepository = patientNutritionistRepository;
        }

        [HttpGet("GetPatientNutritionists")]
        public async Task<IActionResult> GetPatientNutritionists()
        {
            var nutritionists = await _patientNutritionistRepository.GetAll();
            return Ok(nutritionists);
        }
        [HttpGet("GetPatientNutritionistById")]
        public async Task<IActionResult> GetPatientNutritionistById(int id)
        {
            var nutritionist = await _patientNutritionistRepository.GetById(x => x.Id == id);
            if (nutritionist == null)
            {
                return NotFound();
            }
            return Ok(nutritionist);
        }
    }
}
