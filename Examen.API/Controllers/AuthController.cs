using Examen.API.ApiDtos;
using Examen.Business.Interfaces.Services;
using Examen.Data.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Examen.API.Controllers
{
    //Controller API para autenticacion 
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]LoginApiDto dto)
        {
            //Realiza el logIn
            var result = await _authService.LoginAsync(dto.Usuario, dto.Password);

            //Valida el acceso
            if (!result.Success)
                return Unauthorized( new { message = result.Error });

            //Retorna el token y rol
            return Ok(new
            {
                id = result.ID,
                token = result.Token,
                rol = result.Rol
            });
        }
    }

}
