using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;

namespace Examen.Business.Interfaces.Repositories
{
    //Interfaz para el repositorio Usuarios
    public interface IUsuarioRepository
    {
        //Metodos
        Task<DB_USUARIOS?> GetByIdAsync(int id);
        Task<DB_USUARIOS?> GetByUserAsync(string usuario);
        Task<int> GetClienteByIdUser(int id_usuario);
        Task<bool> ExistUsuario(int id_usuario, string usuario);     
        Task<bool> UpdateAsync(DB_USUARIOS usuario);
        Task<bool> DeleteAsync(DB_USUARIOS usuario);
    }
}
