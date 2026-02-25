using Microsoft.AspNetCore.Mvc;

namespace TransmarTask.Controllers
{

    public record LoginRequest(string Username, string Password);

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (req.Username == "admin" && req.Password == "admin")
                return Ok(new { token = "demo-token" });

            return Unauthorized("Invalid credentials");
        }
    }
}
