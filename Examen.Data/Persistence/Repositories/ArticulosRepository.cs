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
    //Repositorio EF de Articulos
    public class ArticulosRepository : IArticulosRepository
    {
        private readonly AppDbContext _db;
        public ArticulosRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<DB_ARTICULOS>> GetAllAsync()
        {
            return await _db.DB_ARTICULOS.Include(e => e.TIENDA).ToListAsync();//Retorna todos los articulos con su tienda correspondiente
        }

        public async Task<DB_ARTICULOS?> GetByIdAsync(int id)
        {
            return await _db.DB_ARTICULOS.Include(e => e.TIENDA).AsNoTracking().FirstOrDefaultAsync(a => a.ID_ARTICULO == id);//Retorna un articulo por su id junto con la info de su tienda, no genera tracking
        }

        public async Task<bool> ExistCodigoinTienda(int id_articulo, string codigo, int id_tienda)
        {
            //Valida si existe otro articulo con el mismo codigo en la misma tienda
            var valid = await _db.DB_ARTICULOS.FirstOrDefaultAsync(a => a.CODIGO == codigo && a.ID_TIENDA == id_tienda && a.ID_ARTICULO != id_articulo);
            return valid != null;
        }

        public async Task<bool> AddAsync(DB_ARTICULOS articulo)
        {
            //Agrega un nuevo articulo
            _db.DB_ARTICULOS.Add(articulo);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(DB_ARTICULOS articulo)
        {
            //Actualiza un articulo 
            _db.DB_ARTICULOS.Update(articulo);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(DB_ARTICULOS articulo)
        {
            //Elimina un articulo
            _db.DB_ARTICULOS.Remove(articulo);
            return await _db.SaveChangesAsync() > 0;
        }
    }
}
