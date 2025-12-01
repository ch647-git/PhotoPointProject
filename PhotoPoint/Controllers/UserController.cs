using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhotoPoint.Models;

namespace PhotoPoint.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public List<User> users = new List<User>()
        {
            new User(){FirstName = "aaa" ,LastName = "aaa"},
            new User(){FirstName = "bbb" ,LastName = "bbb"}


        };
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(users);
        }
        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            try
            {
         
                users.Add(user);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


    }
}
