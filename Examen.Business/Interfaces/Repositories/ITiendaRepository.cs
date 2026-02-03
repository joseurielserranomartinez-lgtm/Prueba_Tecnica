using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;

namespace Examen.Business.Interfaces.Repositories
{
    //Interfaz para el repositorio Tienda
    public interface ITiendaRepository
    {
        //Metodos
        Task<List<DB_TIENDA>> GetAllAsync();
        Task<DB_TIENDA?> GetByIdAsync(int id);
        Task<bool> ExistSucursal(int id_tienda,string sucursal, string direccion);
        Task<bool> AddAsync(DB_TIENDA tienda);
        Task<bool> UpdateAsync(DB_TIENDA tienda);
        Task<bool> DeleteAsync(DB_TIENDA tienda);

    }
}
