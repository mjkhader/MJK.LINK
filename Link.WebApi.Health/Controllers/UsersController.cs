using Link.BusinessModel.Core.DTO.User;
using Link.DataAccess.Core.Base;
using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Link.DataAccess.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Link.WebApi.Health.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        [HttpGet("GetAll")]
        public IActionResult GetAllUser()
        {
            var user = _userRepository.GetAll();
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpGet("GetUserById")]
        public IActionResult GetUserById(int id)
        {
            var user = _userRepository.GetById(x => x.Id == id);
            if (user == null) return NotFound();
            return Ok(user);
        }
    }
}
