using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;

namespace Examen.Business.Interfaces.Repositories
{
    //Interfaz para el repositorio Articulos
    public interface IArticulosRepository
    {
        //Metodos
        Task<List<DB_ARTICULOS>> GetAllAsync();
        Task<DB_ARTICULOS?> GetByIdAsync(int id);
        Task<bool> ExistCodigoinTienda(int id_articulo, string codigo, int id_tienda);
        Task<bool> AddAsync(DB_ARTICULOS articulo);
        Task<bool> UpdateAsync(DB_ARTICULOS articulo);
        Task<bool> DeleteAsync(DB_ARTICULOS articulo);
    }
}
