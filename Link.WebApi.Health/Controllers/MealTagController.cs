using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MealTagController : ControllerBase
    {
        private readonly ITagRepository _tagRepository;
        private readonly IMealTagRepository _mealTagRepository;


        public MealTagController(IMealTagRepository mealTagRepository, ITagRepository tagRepository)
        {
            _mealTagRepository = mealTagRepository;
            _tagRepository = tagRepository;
        }

        [HttpGet("GetMealTagById")]
        public async Task<IActionResult> GetMealTagById(int mealId, int tagId)
        {
            var mealTag = await _mealTagRepository.GetById(x => x.MealId == mealId && x.TagId == tagId);
            if (mealTag == null)
            {
                return NotFound();
            }
            return Ok(mealTag);
        }

        [HttpGet("GetAllTags")]
        public async Task<IActionResult> GetAllTag()
        {
            var mealTags = await _tagRepository.GetAll();
            if (mealTags == null)
            {
                return NotFound();
            }
            return Ok(mealTags);
        }

    }

}
