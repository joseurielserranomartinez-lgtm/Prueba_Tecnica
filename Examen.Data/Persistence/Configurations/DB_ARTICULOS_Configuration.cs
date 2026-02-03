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
    //Configuraciones de DB_ARTICULOS
    public class DB_ARTICULOS_Configuration : IEntityTypeConfiguration<DB_ARTICULOS>
    {
        public void Configure(EntityTypeBuilder<DB_ARTICULOS> builder)
        {

            builder.ToTable("DB_ARTICULOS");

            builder.HasKey(e => e.ID_ARTICULO);

            builder.Property(e => e.DESCRIPCION)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(e => new { e.CODIGO, e.ID_TIENDA })
                .IsUnique();
            builder.Property(e => e.CODIGO)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(e => e.PRECIO)
                .IsRequired();
            builder.Property(e => e.IMAGEN)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(e => e.STOCK)
                .IsRequired();

            //Relacion 
            builder.HasOne(e => e.TIENDA)
               .WithMany(c => c.ARTICULOS)
               .HasForeignKey(e => e.ID_TIENDA)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
