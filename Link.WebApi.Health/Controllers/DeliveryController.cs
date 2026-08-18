using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryController : ControllerBase
    {
        private readonly IDeliveryRepository _deliveryRepository;
        private readonly IDriversRepository _driversRepository;
        private readonly IDriverLocationRepository _driverLocationRepository;
        public DeliveryController(IDeliveryRepository deliveryRepository, 
            IDriversRepository driversRepository, 
            IDriverLocationRepository driverLocationRepository)
        {
            _deliveryRepository = deliveryRepository;
            _driversRepository = driversRepository;
            _driverLocationRepository = driverLocationRepository;
        }
        [HttpGet("GetAllDeliveries")]
        public async Task<IActionResult> GetAllDeliveries()
        {
            var deliveries = await _deliveryRepository.GetAll();
            if (deliveries == null)
            {
                return NotFound();
            }
            return Ok(deliveries);
        }

        [HttpGet("GetDeliveriesById")]
        public async Task<IActionResult> GetDeliveriesById(int id)
        {
            var delivery = await _deliveryRepository.GetById(d => d.Id == id);
            if (delivery == null)
            {
                return NotFound();
            }
            return Ok(delivery);
        }
       

        // FOR DRIVER
        [HttpGet("GetDriver")]
        public async Task<IActionResult> GetDriver(int id)
        {
            var driver = await _driversRepository.GetById(x => x.Id == id );
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }

        [HttpGet("GetAllDriver")]
        public async Task<IActionResult> GetAllDriver()
        {
            var driver = await _driversRepository.GetAll();
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }



        [HttpGet("GetDriverLocation")]
        public async Task<IActionResult> GetDriverLocation(int id)
        {
            var driver = await _driverLocationRepository.GetById(x => x.Id == id);
            if (driver == null)
            {
                return NotFound();
            }
            return Ok(driver);
        }
        [HttpGet("GetDriverLocationAll")]
        public async Task<IActionResult> GetDriverLocationAll()
        {
            var drivers = await _driverLocationRepository.GetAll();
            if (drivers == null)
            {
                return NotFound();
            }
            return Ok(drivers);
        }
    }
}
