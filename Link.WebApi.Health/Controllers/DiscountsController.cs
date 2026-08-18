using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountsController : ControllerBase
    {
        private readonly IDoctorRestaurantDiscountRepository _doctorRestaurantDiscountRepository;

        public DiscountsController(IDoctorRestaurantDiscountRepository doctorRestaurantDiscountRepository)
        {
            _doctorRestaurantDiscountRepository = doctorRestaurantDiscountRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetDiscounts()
        {
            var discounts = await _doctorRestaurantDiscountRepository.GetAll();
            if (discounts == null)
            {
                return NotFound();
            }
            return Ok(discounts);
        }
    }
}
