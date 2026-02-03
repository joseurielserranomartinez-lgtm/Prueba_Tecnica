using Microsoft.AspNetCore.Mvc;
using Examen.Business.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Examen.Business.Interfaces.Services;
using Examen.API.ApiDtos;
using Examen.API.Extensions;
using Examen.API.Mappers;

namespace Examen.API.Controllers
{
    //Controller API de Articulos - Autorizado 
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ArticulosController : Controller
    {
        private readonly IArticulosService _service;
        public ArticulosController(IArticulosService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetArticulos()
        {
            var articulos = await _service.GetAllAsync();

            //Mapeamos usando el mapper
            var c = articulos.Select(v => v.ToApiDto()).ToList();

            return Ok(c);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetArticuloById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();//No existe el articulo

            var c = result.ToApiDto();//Mapeamos usando el mapper

            return Ok(c);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        public async Task<IActionResult> SaveArticulo([FromBody] ArticulosApiDto articulo)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);//Modelo invalido 

            var c = articulo.ToDto(); //Mapeamos usando el mapper

            var result = await _service.AddAsync(c);
            return result.ToActionResult(this);//Usamos la extension para retornar el codigo http
        }

        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArticulo(int id, [FromBody] ArticulosApiDto articulo)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);//Modelo invalido 
            if (id != articulo.ID_ARTICULO) return BadRequest("Los ID no coinciden");

            var c = articulo.ToDto(); //Mapeamos usando el mapper

            var result = await _service.UpdateAsync(c);
            return result.ToActionResult(this);//Retornamos el codigo http usando la extension
        }

        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticulo(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.ToActionResult(this);//Retornamos el codigo http usando la extension
        }
    }
}
