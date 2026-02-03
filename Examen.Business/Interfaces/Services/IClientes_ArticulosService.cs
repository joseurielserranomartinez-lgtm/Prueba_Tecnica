using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Business.Shared;

namespace Examen.Business.Interfaces.Services
{
    //Interfaz de los servicios de Clientes Articulos
    public interface IClientes_ArticulosService
    {
        Task<List<Clientes_ArticulosDto>> GetAllAsync(int id_cliente, bool estatus);
        Task<ServiceResult> AddAsync(Clientes_ArticulosDto cliente);
        Task<ServiceResult> UpdateAsync(Clientes_ArticulosDto cliente);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
