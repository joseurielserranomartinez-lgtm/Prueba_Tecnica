using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Examen.Entities;
using Examen.Business.Interfaces.Repositories;
using System.Reflection.Metadata.Ecma335;
using Azure.Core;

namespace Examen.Data.Persistence.Repositories
{
    //Repositorio EF de Usuarios
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _db;
        public UsuarioRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<DB_USUARIOS?> GetByIdAsync(int id)
        {
            //Retorna un usuario por su id, no crea tracking 
            return await _db.DB_USUARIOS.AsNoTracking().FirstOrDefaultAsync(u => u.ID_USUARIO == id);
        }

        public async Task<DB_USUARIOS?> GetByUserAsync(string usuario)
        {
            //Busca un usuario y lo retorna
            return await _db.DB_USUARIOS.AsNoTracking().FirstOrDefaultAsync(u => u.USUARIO == usuario);
        }

        public async Task<int> GetClienteByIdUser(int id_usuario)
        {
            //Busca y retorna el id del cliente que este relacionado al usuario 
            var client = await _db.DB_CLIENTES.AsNoTracking().FirstOrDefaultAsync(q => q.ID_USUARIO == id_usuario);
            return (client == null) ? 0 : client.ID_CLIENTE;
        }

        public async Task<bool> ExistUsuario(int id_usuario, string usuario)
        {
            //Valida si existe otro registro con el mismo usuario
            var valid = await _db.DB_USUARIOS.FirstOrDefaultAsync(c => c.USUARIO == usuario && c.ID_USUARIO != id_usuario);
            return valid != null;
        }

        public async Task<bool> UpdateAsync(DB_USUARIOS usuario)
        {
            //Actualiza un usuario
            _db.DB_USUARIOS.Update(usuario);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(DB_USUARIOS usuario)
        {
            //Elimina un usuario
            _db.DB_USUARIOS.Remove(usuario);
            return await _db.SaveChangesAsync() > 0;
        }
    }
}
