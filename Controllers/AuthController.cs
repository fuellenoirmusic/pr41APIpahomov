using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
namespace StaffAccessApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SymmetricSecurityKey key;
        public AuthController(SymmetricSecurityKey signingKey)
        {
            key = signingKey; // Получаем ключ из контейнера
        }
        public record LoginData(string Login, string Password);
        [HttpPost("login")]
        public IActionResult Login(LoginData user)
        {
            if (user.Login != "manager" || user.Password != "123456")
                return Unauthorized();

            var token = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256));

            return Ok(new
            {
                success = true,
                message = "Вход выполнен",
                data = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}
