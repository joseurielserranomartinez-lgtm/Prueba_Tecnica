using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Business.Interfaces.Repositories;
using Examen.Business.Interfaces.Services;
using Examen.Entities;
using Examen.Business.Shared;
using Examen.Business.Mappers;

namespace Examen.Business.Service
{
    //Servicios de Articulos
    public class ArticulosService : IArticulosService
    {
        private readonly IArticulosRepository _repo;

        public ArticulosService(IArticulosRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ArticulosDto>> GetAllAsync()
        {
            var articulos = await _repo.GetAllAsync();//Obtiene los articulos
            return articulos.Select(v => v.ToDto()).ToList();//Mapea utilizando el mapper 
        }

        public async Task<ArticulosDto?> GetByIdAsync(int id)
        {
            var articulo = await _repo.GetByIdAsync(id);//Obtiene el articulo del id
            if (articulo == null) return null;//Si el articulo no existe, retorna null
            
            //Mapeamos y retornamos
            return articulo.ToDto();
        }

        public async Task<ServiceResult> AddAsync(ArticulosDto articulo)
        {
            //Valida si ya existe un articulo con el mismo codigo en la misma sucursal
            if (await _repo.ExistCodigoinTienda(articulo.ID_ARTICULO, articulo.CODIGO, articulo.ID_TIENDA))
            {
                return ServiceResult.Fail(ErrorStatus.Duplicate,"Ya existe un articulo con el mismo codigo en la tienda seleccionada");
            }
            //Mapeamos con mapper para envio
            var a = articulo.ToEntity();

            //Valida e indica el estato de la operacion 
            if (await _repo.AddAsync(a))
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error,"Ocurrio un error al guardar el articulo");
            }

        }

        public async Task<ServiceResult> UpdateAsync(ArticulosDto articulo)
        {
            //Valida si existe otro articulo con el mismo codigo en la misma sucursal
            if (await _repo.ExistCodigoinTienda(articulo.ID_ARTICULO, articulo.CODIGO, articulo.ID_TIENDA))
            {
                return ServiceResult.Fail(ErrorStatus.Duplicate,"Ya existe un articulo con el mismo codigo en la tienda seleccionada");
            }
            
            var valid = await _repo.GetByIdAsync(articulo.ID_ARTICULO);//Verifica la existencia del articulo
            if (valid == null) return ServiceResult.Fail(ErrorStatus.NotFound,"El articulo no existe");

            //Mapeamos con mapper para enviar los datos
            var u = articulo.ToEntity();

            //Valida e indica el estado de la operacion
            if (await _repo.UpdateAsync(u))
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error,"Ocurrio un error al actualizar el articulo");
            }
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var valid = await _repo.GetByIdAsync(id);//Valida que exista el articulo
            if(valid == null) return ServiceResult.Fail(ErrorStatus.NotFound,"El articulo no existe");

            //Valida e indica el estado de la operacion
            if ( await _repo.DeleteAsync(valid))
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error,"Ocurrio un error al eliminar el articulo");
            }
        }
    }
}
