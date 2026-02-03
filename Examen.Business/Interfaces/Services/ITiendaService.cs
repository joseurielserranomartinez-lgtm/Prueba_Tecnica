using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Shared;
using Examen.Business.Dtos;

namespace Examen.Business.Interfaces.Services
{
    //Interfaz para service de Tienda
    public interface ITiendaService
    {
        //Metodos
        Task<List<TiendaDto>> GetAllAsync();
        Task<TiendaDto?> GetByIdAsync(int id);
        Task<ServiceResult> AddAsync(TiendaDto tienda);
        Task<ServiceResult> UpdateAsync(TiendaDto tienda);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
