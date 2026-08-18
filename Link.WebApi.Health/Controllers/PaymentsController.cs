using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentsController(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }
        [HttpGet("GetPayments")]
        public async Task<IActionResult> GetAll()
        {
            var payments = await _paymentRepository.GetAll();
            return Ok(payments);
        }
        [HttpGet("GetPaymentById")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _paymentRepository.GetById(x => x.Id == id);
            if (payment == null)
            {
                return NotFound();
            }
            return Ok(payment);
        }
    }
}
