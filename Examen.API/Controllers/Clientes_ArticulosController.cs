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
    //Controller API de Clientes Articulos - Autorizado solo para cliente 
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class Clientes_ArticulosController : Controller
    {
        private readonly IClientes_ArticulosService _service;
        public Clientes_ArticulosController(IClientes_ArticulosService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Cliente")]
        [HttpGet]
        public async Task<IActionResult> GetCompras([FromQuery] int? id_cliente, [FromQuery] bool? estatus)
        {
            //Valida que exista el id_cliente
            if(!id_cliente.HasValue) return BadRequest("El Cliente es obligatorio");

            //Valida que exista el estatus
            if (!estatus.HasValue) return BadRequest("El Estatus es obligatorio");

            //Convertidos los campos en datos no nulleables
            var id = Convert.ToInt32(id_cliente);
            var status = Convert.ToBoolean(estatus);

            var compras = await _service.GetAllAsync(id,status);

            //Mapeamos usando el mapper
            var c = compras.Select(v => v.ToApiDto()).ToList();

            return Ok(c);
        }       

        [Authorize(Roles = "Cliente")]
        [HttpPost]
        public async Task<IActionResult> SaveCompra([FromBody] Clientes_ArticulosApiDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);//Modelo invalido 

            var c = model.ToDto(); //Mapeamos usando el mapper

            var result = await _service.AddAsync(c);
            return result.ToActionResult(this);//Usamos la extension para retornar el codigo http
        }

        [Authorize(Roles = "Cliente")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompra(int id, [FromBody] Clientes_ArticulosApiDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);//Modelo invalido 
            if (id != model.ID_ARTICULO) return BadRequest("Los ID no coinciden");

            var c = model.ToDto(); //Mapeamos usando el mapper

            var result = await _service.UpdateAsync(c);
            return result.ToActionResult(this);//Retornamos el codigo http usando la extension
        }

        [Authorize(Roles = "Cliente")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompra(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.ToActionResult(this);//Retornamos el codigo http usando la extension
        }
    }
}

