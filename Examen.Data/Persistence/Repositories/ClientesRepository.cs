using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;
using Microsoft.EntityFrameworkCore;
using Examen.Business.Interfaces.Repositories;

namespace Examen.Data.Persistence.Repositories
{
    //Repositorio EF de Clientes
    public class ClientesRepository : IClientesRepository
    {
        private readonly AppDbContext _db;
        public ClientesRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<DB_CLIENTES>> GetAllAsync()
        {
            //Retorna todos los clientes junto con su usuario 
            return await _db.DB_CLIENTES.Include(e => e.USUARIOS).ToListAsync();
        }

        public async Task<DB_CLIENTES?> GetByIdAsync(int id)
        {
            //Busca y retorna un cliente y su usuario por su id, no genera Tracking
            return await _db.DB_CLIENTES.AsNoTracking().Include(e => e.USUARIOS).FirstOrDefaultAsync(c => c.ID_CLIENTE == id);
        }

        public async Task<bool> AddAsync(DB_CLIENTES cliente, DB_USUARIOS usuario)//Crea un cliente y a su usuario relacionado
        {
            //Iniciamos una transaccion
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {               
                _db.DB_USUARIOS.Add(usuario); //Agrega el usuario
                await _db.SaveChangesAsync();

                cliente.ID_USUARIO = usuario.ID_USUARIO;
                
                _db.DB_CLIENTES.Add(cliente);//Agrega el cliente
                await _db.SaveChangesAsync();
                
                await transaction.CommitAsync();//Commit 
                return true;
            }
            catch
            {
                //Si algo falla realiza un rollback
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> UpdateAsync(DB_CLIENTES cliente, DB_USUARIOS usuario)//Actualiza un cliente y su usuario
        {
            //Iniciamos una transaccion
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {                
                _db.DB_USUARIOS.Update(usuario);//Actualiza el usuario 
                await _db.SaveChangesAsync();               
                
                _db.DB_CLIENTES.Update(cliente);//Actualiza el cliente
                await _db.SaveChangesAsync();
                
                await transaction.CommitAsync();//Commit
                return true;
            }
            catch
            {
                //Si algo falla realiza un rollback
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}
