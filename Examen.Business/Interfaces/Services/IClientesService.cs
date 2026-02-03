using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Business.Shared;

namespace Examen.Business.Interfaces.Services
{
    //Interfaz para el service Clientes
    public interface IClientesService
    {
        //Metodos
        Task<List<ClientesDto>> GetAllAsync();
        Task<ClientesDto?> GetByIdAsync(int id);
        Task<ServiceResult> AddAsync(ClienteUsuarioCreateDto cliente);
        Task<ServiceResult> UpdateAsync(ClientesDto cliente);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
