using Link.DataAccess.Core.Base;
using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurantRepository _restaurantRepository;

        public RestaurantController(IRestaurantRepository restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }

        [HttpGet("GetRestaurantById")]
        public async Task<IActionResult> GetRestaurantById(int id)
        {
            var restaurant = await _restaurantRepository.GetById(x => x.Id == id);
            if (restaurant == null)
            {
                return NotFound();
            }
            return Ok(restaurant);
        }

        [HttpGet("GetRestaurant")]
        public async Task<IActionResult> GetRestaurant()
        {
            var restaurant = await _restaurantRepository.GetAll();
            if (restaurant == null)
            {
                return NotFound();
            }
            return Ok(restaurant);
        }
    }
}
