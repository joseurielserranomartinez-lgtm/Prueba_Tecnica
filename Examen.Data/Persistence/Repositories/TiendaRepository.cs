using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;
using Examen.Business.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Examen.Data.Persistence.Repositories
{
    //Repositorio EF de Tienda
    public class TiendaRepository :ITiendaRepository
    {
        private readonly AppDbContext _db;
        public TiendaRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<DB_TIENDA>> GetAllAsync()
        {
            //Returna todos las tiendas registradas
            return await _db.DB_TIENDA.ToListAsync();
        }

        public async Task<DB_TIENDA?> GetByIdAsync(int id)
        {
            //Regresa el registro de la tienda mediante su ID
            return await _db.DB_TIENDA.AsNoTracking().FirstOrDefaultAsync(q => q.ID_TIENDA == id);
        }

        public async Task<bool> ExistSucursal(int id_tienda, string sucursal, string direccion)
        {
            //Busca otro registro con la misma sucursal y direccion e indica si lo encontro
            var valid = await _db.DB_TIENDA.FirstOrDefaultAsync(q => q.SUCURSAL == sucursal && q.DIRECCION == direccion && q.ID_TIENDA != id_tienda);
            return valid != null;
        }

        public async Task<bool> AddAsync(DB_TIENDA tienda)
        {
            //Crea un registro
            _db.DB_TIENDA.Add(tienda);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(DB_TIENDA tienda)
        {
            //Actualiza un registro
            _db.DB_TIENDA.Update(tienda);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(DB_TIENDA tienda)
        {
            //Elimina un registro
            _db.DB_TIENDA.Remove(tienda);
            return await _db.SaveChangesAsync() > 0;
        }
    }
}
