using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Business.Shared;

namespace Examen.Business.Interfaces.Services
{
    //Interfaz para el service Articulos
    public interface IArticulosService
    {
        //Metodos
        Task<List<ArticulosDto>> GetAllAsync();
        Task<ArticulosDto?> GetByIdAsync(int id);
        Task<ServiceResult> AddAsync(ArticulosDto articulo);
        Task<ServiceResult> UpdateAsync(ArticulosDto articulo);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
