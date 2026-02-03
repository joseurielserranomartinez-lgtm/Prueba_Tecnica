using Examen.API.ApiDtos;
using Examen.API.Mappers;
using Examen.Business.Interfaces.Services;
using Examen.API.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.API.Controllers
{
    //Controller API de Usuarios - Autorizado solo para el administrador
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : Controller
    {
        private readonly IUsuariosService _service;
        public UsuariosController(IUsuariosService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUsuario(int id, [FromBody] UsuarioApiDto usuario)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);//Modelo invalido
            if(id != usuario.ID_USUARIO) return BadRequest("Los ID no coinciden");

            //Mapeamos usando mapper
            var u = usuario.ToDto();

            var result = await _service.UpdateUsuario(u);
            return result.ToActionResult(this);//Retornamos el codigo HTTP usando la extension
        }
    }
}
