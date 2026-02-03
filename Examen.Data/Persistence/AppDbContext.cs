using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace Examen.Data.Persistence
{
    //Contexto de la base de datos
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        //Tablas
        public DbSet<DB_CLIENTES> DB_CLIENTES => Set<DB_CLIENTES>();
        public DbSet<DB_ARTICULOS> DB_ARTICULOS => Set<DB_ARTICULOS>();
        public DbSet<DB_CLIENTES_ARTICULOS> DB_CLIENTES_ARTICULOS => Set<DB_CLIENTES_ARTICULOS>();
        public DbSet<DB_TIENDA> DB_TIENDA => Set<DB_TIENDA>();
        public DbSet<DB_USUARIOS> DB_USUARIOS => Set<DB_USUARIOS>();

        protected override void  OnModelCreating(ModelBuilder modelBuilder)
        {
            //Se usan las configuraciones de los archivos de configuracion
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
