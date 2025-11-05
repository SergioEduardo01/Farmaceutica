using Farmaceutica.Application.Services;
using Farmaceutica.Core.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Farmaceutica.Api.Controllers.Acceso
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AuthService _authService;

        public LoginController(AuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto.UsuarioNombre, dto.Password);

            if (token == null)
                return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });

            return Ok(new { token });
        }
    }
}
