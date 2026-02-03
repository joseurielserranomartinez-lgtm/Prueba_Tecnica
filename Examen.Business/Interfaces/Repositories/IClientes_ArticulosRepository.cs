using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;

namespace Examen.Business.Interfaces.Repositories
{
    //Interfaz para el repositoio de clientes articulos
    public interface IClientes_ArticulosRepository
    {
        //Metodos
        Task<List<DB_CLIENTES_ARTICULOS>> GetAllAsync(int cliente, bool estatus);
        Task<DB_CLIENTES_ARTICULOS?> GetByIDAsync(int id_compra);
        Task<bool> AddAsync(DB_CLIENTES_ARTICULOS model);
        Task<bool> UpdateAsync(DB_CLIENTES_ARTICULOS model);
        Task<bool> DeleteAsync(DB_CLIENTES_ARTICULOS model);
    }
}
