using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthConditionsController : ControllerBase
    {
        private readonly IUserCondition _userCondition;
        private readonly IConditionRepository _conditionRepository;
        public HealthConditionsController(IUserCondition userCondition, IConditionRepository conditionRepository)
        {
            _conditionRepository = conditionRepository;
            _userCondition = userCondition;
        }

        [HttpGet("GetUserHealthConditions")]
        public async Task<IActionResult> GetUserHealthConditions()
        {
            var UserConditions = await _userCondition.GetAll();
            return Ok(UserConditions);
        }
        [HttpGet("GetUserHealthConditionsByUserId/{userId}")]
        public async Task<IActionResult> GetUserHealthConditionsByUserId(int userId)
        {
            var UserConditions = await _userCondition.GetById(x => x.UserId == userId);
            return Ok(UserConditions);
        }

        [HttpGet("GetHealthConditions")]
        public async Task<IActionResult> GetHealthConditions()
        {
            var HealthConditions = await _conditionRepository.GetAll();
            return Ok(HealthConditions);
        }

        [HttpGet("GetHealthConditionsById/{id}")]
        public async Task<IActionResult> GetHealthConditionsById(int id)
        {
            var HealthConditions = await _conditionRepository.GetById(x => x.ConditionId == id);
            return Ok(HealthConditions);
        }



    }
}
