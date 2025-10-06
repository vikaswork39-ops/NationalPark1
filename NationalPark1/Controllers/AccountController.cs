using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NationalPark1.Models;
using NationalPark1.Repository.IRepository;

namespace NationalPark1.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;
        public AccountController(IUserRepository userRepository)
        {
         _userRepository = userRepository;   
        }
        [HttpPost("register")]
        public IActionResult Register([FromBody]User user)
        {
            if (ModelState.IsValid)
            {
                var isuniqueUser=_userRepository.IsUniqueUser(user.Name);
                if (!isuniqueUser) return BadRequest("user in use!!");
                var Userinfo=_userRepository.Register(user.Name, user.Password);
                if(Userinfo == null) return NotFound();
                user=Userinfo;
            }
            return Ok(user);

        }
        [HttpPost("Login")]
        public IActionResult Login([FromBody]User user)
        {
            var Userindb=_userRepository.Authenticate(user.Name,user.Password);
            if (Userindb == null) return BadRequest("wrong user /pwd!!");
            return Ok(Userindb);
        }
    }
}
