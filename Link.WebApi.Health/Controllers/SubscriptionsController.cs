using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionDayMealRepository _subscriptionDayMealRepository;
        private readonly ISubscriptionDayRepository _subscriptionDayRepository;
        private readonly ISubscriptionRepository _subscriptionRepository;
        public SubscriptionsController(ISubscriptionDayMealRepository subscriptionDayMealRepository, 
            ISubscriptionDayRepository subscriptionDayRepository, 
            ISubscriptionRepository subscriptionRepository)
        {
            _subscriptionDayMealRepository = subscriptionDayMealRepository;
            _subscriptionDayRepository = subscriptionDayRepository;
            _subscriptionRepository = subscriptionRepository;
        }

        [HttpGet("GetSubscriptions")]
        public async Task<IActionResult> Get()
        {
            var subscriptions = await _subscriptionRepository.GetAll();
            if (subscriptions == null)
            {
                return NotFound();
            }
            return Ok(subscriptions);
        }

        [HttpGet("GetSubscriptionsById")]
        public async Task<IActionResult> GetSubscriptionById(int id)
        {
            var subscriptions = await _subscriptionRepository.GetById(x => x.Id == id);
            if (subscriptions == null)
            {
                return NotFound();
            }
            return Ok(subscriptions);
        }

        [HttpGet("GetSubscriptionDays")]
        public async Task<IActionResult> GetSubscriptionDays()
        {
            var subscriptions = await _subscriptionDayRepository.GetAll();
            if (subscriptions == null)
            {
                return NotFound();
            }
            return Ok(subscriptions);
        }

        [HttpGet("GetSubscriptionDaysById")]
        public async Task<IActionResult> GetSubscriptionDayById(int id)
        {
            var subscriptions = await _subscriptionDayRepository.GetById(x => x.Id == id);
            if (subscriptions == null)
            {
                return NotFound();
            }
            return Ok(subscriptions);
        }
        [HttpGet("GetSubscriptionDaysMeals")]
        public async Task<IActionResult> GetSubscriptionDaysMeals()
        {
            var subscriptions = await _subscriptionDayMealRepository.GetAll();
            if (subscriptions == null)
            {
                return NotFound();
            }
            return Ok(subscriptions);
        }

        [HttpGet("GetSubscriptionDaysMealsById")]
        public async Task<IActionResult> GetSubscriptionDaysMealById(int id)
        {
            var subscriptions = await _subscriptionDayMealRepository.GetById(x => x.Id == id);
            if (subscriptions == null)
            {
                return NotFound();
            }
            return Ok(subscriptions);
        }



    }
}
