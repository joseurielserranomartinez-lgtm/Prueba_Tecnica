using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Examen.Data.Persistence.Configurations
{
    //Configuraciones de DB_CLIENTES_ARTICULOS
    public class DB_CLIENTES_ARTICULOS_Configuration : IEntityTypeConfiguration<DB_CLIENTES_ARTICULOS>
    {
        public void Configure(EntityTypeBuilder<DB_CLIENTES_ARTICULOS> builder)
        {
            builder.ToTable("DB_CLIENTES_ARTICULOS");

            builder.HasKey(e => e.ID_CLIENTE_ARTICULO);

            builder.Property(e => e.CANTIDAD)
                .IsRequired();
            builder.Property(e => e.FECHA)
                .IsRequired();
            builder.Property(e => e.ESTATUS_VENTA)
                .IsRequired()
                .HasComment("1 - Vendida, 0 - Pendiente");

            //Relaciones
            builder.HasOne(ca => ca.ARTICULO)
            .WithMany(a => a.CLIENTES_ARTICULOS)
            .HasForeignKey(ca => ca.ID_ARTICULO).
            OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ca => ca.CLIENTE)
           .WithMany(a => a.CLIENTES_ARTICULOS)
           .HasForeignKey(ca => ca.ID_CLIENTE)
           .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
