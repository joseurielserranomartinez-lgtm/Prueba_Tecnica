using Microsoft.AspNetCore.Mvc;
using Examen.API.Mappers;
using Examen.Business.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Examen.API.ApiDtos;
using Examen.API.Extensions;
using Examen.Business.Shared;

namespace Examen.API.Controllers
{
    //Controller API de Clientes - Autorizado solo para el administrador 
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : Controller
    {
        private readonly IClientesService _service;
        public ClientesController(IClientesService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public async Task<IActionResult> GetClientes()
        {
            var clientes = await _service.GetAllAsync();

            //Mapeamos usando mapper
            var c = clientes.Select(v => v.ToApiDto()).ToList(); 

            return Ok(c);
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClienteById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();//No existe el cliente

            //Mapeamos usando mapper
            var c = result.ToApiDto();

            return Ok(c);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        public async Task<IActionResult> SaveCliente([FromBody] ClienteUsuarioCreateApiDto cliente)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);//Modelo invalido 
          
            var c = cliente.ToDto(); //Mapeamos usando mapper

            var result = await _service.AddAsync(c);            
            return result.ToActionResult(this);//Retornamos el codigo HTTP usando la extension
        }

        [Authorize(Roles = "Administrador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCliente(int id, [FromBody] ClienteApiDto cliente)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);//Modelo invalido
            if(id != cliente.ID_CLIENTE) return BadRequest("Los ID no coinciden");

            var c = cliente.ToDto(); //Mapeamos usando mapper

            var result = await _service.UpdateAsync(c);
            return result.ToActionResult(this);//Retornamos el codigo HTTP usando la extension 
        }

        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.ToActionResult(this);//Retornamos el codigo http
        }
    }
}
