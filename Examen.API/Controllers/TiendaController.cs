using Microsoft.AspNetCore.Mvc;
using Examen.API.Mappers;
using Examen.API.Extensions;
using Examen.Business.Shared;
using Examen.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Examen.API.ApiDtos;

namespace Examen.API.Controllers
{
    //Controller API de Tienda - Autorizado solo para el administrador
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TiendaController : Controller
    {
        private readonly ITiendaService _service;
        public TiendaController(ITiendaService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetTiendas()
        {
            var tiendas = await _service.GetAllAsync();//Tiendas registradas

            var c = tiendas.Select(v => v.ToApiDto()).ToList();//Mapeamos usando el maper

            return Ok(c);
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTiendaById(int id)
        {
            var tienda = await _service.GetByIdAsync(id);
            if(tienda == null) return NotFound();//No existe la tienda

            return Ok(tienda.ToApiDto());//Mapea con mapper y retorna 
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        public async Task<IActionResult> SaveTienda([FromBody] TiendaApiDto tienda)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);//Modelo Invalido

            //Mapeamos y enviamos la informacion
            var result = await _service.AddAsync(tienda.ToDto());

            return result.ToActionResult(this);//Retoramos el codigo http mediante la extension
        }

        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTienda(int id, [FromBody] TiendaApiDto tienda)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);//Modelo Invalido
            if(id != tienda.ID_TIENDA) return BadRequest("Los ID no coinciden");

            //Mapeamos con mapper
            var c = tienda.ToDto();

            var result = await _service.UpdateAsync(c);
            return result.ToActionResult(this);//Retornamos el codigo http mediante la extencion
        }

        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTienda(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.ToActionResult(this);//Retornamos el codigo http mediante la extencion 
        }
    }
}
