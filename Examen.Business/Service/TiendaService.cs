using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Business.Shared;
using Examen.Business.Interfaces.Services;
using Examen.Business.Interfaces.Repositories;
using Examen.Entities;
using Examen.Business.Mappers;
using System.ComponentModel.Design;

namespace Examen.Business.Service
{
    //Servicios de Tiendas
    public class TiendaService : ITiendaService
    {
        private readonly ITiendaRepository _repo;
        public TiendaService(ITiendaRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<TiendaDto>> GetAllAsync()
        {
            var tiendas = await _repo.GetAllAsync();
            return tiendas.Select(t => t.ToDto()).ToList();//Mapea utilizando mapper y retorna las tiendas
        }

        public async Task<TiendaDto?> GetByIdAsync(int id)
        {
            var tienda = await _repo.GetByIdAsync(id);//Obtiene la tienda
            if (tienda == null) return null;//No existe la tienda, retorna null

            //Mapea y retorna 
            return tienda.ToDto();
        }

        public async Task<ServiceResult> AddAsync(TiendaDto tienda)
        {
            //Valida si existe otra sucursal con la misma direccion
            if (await _repo.ExistSucursal(tienda.ID_TIENDA, tienda.SUCURSAL, tienda.DIRECCION))
            {
                return ServiceResult.Fail(ErrorStatus.Duplicate, "Ya existe esta sucursal en la misma dirección");
            }

            //Mapeamos con mapper
            var t = tienda.ToEntity();

            if (await _repo.AddAsync(t))//Guarda y valida la operacion
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al guardar la tienda");
            }
        }

        public async Task<ServiceResult> UpdateAsync(TiendaDto tienda)
        {
            //Valida si existe otra sucursal con la misma direccion
            if (await _repo.ExistSucursal(tienda.ID_TIENDA, tienda.SUCURSAL, tienda.DIRECCION))
            {
                return ServiceResult.Fail(ErrorStatus.Duplicate, "Ya existe esta sucursal en la misma dirección");
            }

            //Valida la existencia del registro 
            var valid = await _repo.GetByIdAsync(tienda.ID_TIENDA);
            if (valid == null) return ServiceResult.Fail(ErrorStatus.NotFound, "La tienda no existe");

            //Mapeamos con mapper
            var t = tienda.ToEntity();

            if (await _repo.UpdateAsync(t))//Acualiza y valida la operacion
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al actualizar la tienda");
            }
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            //Valida la existencia del registro 
            var valid = await _repo.GetByIdAsync(id);
            if (valid == null) return ServiceResult.Fail(ErrorStatus.NotFound, "La tienda no existe");

            if (await _repo.DeleteAsync(valid))//Elimina y valida la operacion 
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al eliminar la tienda");
            }
        }
    }
}
