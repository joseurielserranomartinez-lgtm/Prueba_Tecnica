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
    //Repositorio EF de Clientes Articulos 
    public class Clientes_ArticulosRepository : IClientes_ArticulosRepository
    {
        private readonly AppDbContext _db;
        public Clientes_ArticulosRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<DB_CLIENTES_ARTICULOS>> GetAllAsync(int id_cliente, bool estatus)
        {
            //Retorna todas las compras de un cliente en base al estatus proporcionado 
            return await _db.DB_CLIENTES_ARTICULOS.Include(q => q.ARTICULO).Where(q => q.ID_CLIENTE == id_cliente && q.ESTATUS_VENTA == estatus).ToListAsync();
        }

        public async Task<DB_CLIENTES_ARTICULOS?> GetByIDAsync(int id_compra)
        {
            //Retorna todas las compras de un cliente en base al estatus proporcionado 
            return await _db.DB_CLIENTES_ARTICULOS.AsNoTracking().FirstOrDefaultAsync(q => q.ID_CLIENTE_ARTICULO == id_compra);
        }

        public async Task<bool> AddAsync(DB_CLIENTES_ARTICULOS model)
        {
            //Guarda la compra de un cliente 
            _db.DB_CLIENTES_ARTICULOS.Add(model);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateAsync(DB_CLIENTES_ARTICULOS model)
        {
            //Actualiza una compra
            _db.DB_CLIENTES_ARTICULOS.Update(model);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(DB_CLIENTES_ARTICULOS model)
        {
            //Elimina una venta
            _db.DB_CLIENTES_ARTICULOS.Remove(model);
            return await _db.SaveChangesAsync() > 0;
        }
    }
}
