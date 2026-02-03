using Examen.Business.Dtos;
using Examen.Business.Interfaces.Repositories;
using Examen.Business.Interfaces.Services;
using Examen.Business.Mappers;
using Examen.Business.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Service
{
    //Servicios de Clientes Articulos
    public class Clientes_ArticulosService : IClientes_ArticulosService
    {
        private readonly IClientes_ArticulosRepository _repo;
        private readonly IArticulosRepository _repo_articulo;
        private readonly IClientesRepository _repo_cliet;
        public Clientes_ArticulosService(IClientes_ArticulosRepository repo, IArticulosRepository repo_articulo, IClientesRepository repo_client)
        {
            _repo = repo;
            _repo_articulo = repo_articulo;
            _repo_cliet = repo_client;
        }

        public async Task<List<Clientes_ArticulosDto>> GetAllAsync(int id_cliente, bool estatus)
        {
            var compras = await _repo.GetAllAsync(id_cliente,estatus);
            return compras.Select(c => c.ToDto()).ToList();//Mapea utilizando mapper y retorna
        }       

        public async Task<ServiceResult> AddAsync(Clientes_ArticulosDto model)
        {
            //Valida que exista el articulo
            var articulo = await _repo_articulo.GetByIdAsync(model.ID_ARTICULO);
            if (articulo == null) return ServiceResult.Fail(ErrorStatus.NotFound, "El articulo no existe");

            //Valida que exista el cliente
            var cliente = await _repo_cliet.GetByIdAsync(model.ID_CLIENTE);
            if (cliente == null) return ServiceResult.Fail(ErrorStatus.NotFound, "El cliente no existe");

            //Valida el Stock
            if(articulo.STOCK < model.CANTIDAD) return ServiceResult.Fail(ErrorStatus.ValidationFail, "El articulo no cuenta con el Stock suficiente.");

            //Agrega la venta
            if (!await _repo.AddAsync(model.ToEntity())) return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al agregar la venta");
            
            //Actualiza el Stock del articulo
            articulo.STOCK -= model.CANTIDAD;

            if(await _repo_articulo.UpdateAsync(articulo))
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al restar el stock del articulo");
            }
        }

        public async Task<ServiceResult> UpdateAsync(Clientes_ArticulosDto model)
        {           
            //Valida la existencia del registro 
            var valid = await _repo.GetByIDAsync(model.ID_CLIENTE_ARTICULO);
            if (valid == null) return ServiceResult.Fail(ErrorStatus.NotFound, "La compra no existe");

            //Mapeamos con mapper
            var c = model.ToEntity();

            if (await _repo.UpdateAsync(c))//Acualiza y valida la operacion
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al actualizar la compra");
            }
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            //Valida la existencia del registro 
            var valid = await _repo.GetByIDAsync(id);
            if (valid == null) return ServiceResult.Fail(ErrorStatus.NotFound, "La compra no existe");

            //Valida el estatus
            if(valid.ESTATUS_VENTA == true) return ServiceResult.Fail(ErrorStatus.ValidationFail, "La compra ya ha sido pagada, por lo que no se puede cancelar");

            //Obtiene el articulo
            var articulo = await _repo_articulo.GetByIdAsync(valid.ID_ARTICULO);
            if (articulo == null) return ServiceResult.Fail(ErrorStatus.NotFound, "El articulo no existe");

            //Actualiza el Stock del articulo
            articulo.STOCK -= valid.CANTIDAD;

            //Eliminar la compra
            if (!await _repo.DeleteAsync(valid)) return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al eliminar la compra");

            //Actualiza el articulo
            if (await _repo_articulo.UpdateAsync(articulo))
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al actualizar el articulo y su Stock");
            }
        }
    }
}
