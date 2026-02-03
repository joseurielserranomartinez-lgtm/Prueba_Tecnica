using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;

namespace Examen.Business.Interfaces.Repositories
{
    //Interfaz para el repositorio Clientes
    public interface IClientesRepository
    {
        //Metodos
        Task<List<DB_CLIENTES>> GetAllAsync();
        Task<DB_CLIENTES?> GetByIdAsync(int id);        
        Task<bool> AddAsync(DB_CLIENTES cliente, DB_USUARIOS usuario);
        Task<bool> UpdateAsync(DB_CLIENTES cliente, DB_USUARIOS usuario);        
    }
}
