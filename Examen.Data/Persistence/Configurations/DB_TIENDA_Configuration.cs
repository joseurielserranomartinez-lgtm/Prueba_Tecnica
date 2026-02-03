using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;

namespace Examen.Data.Persistence.Configurations
{
    //Configuraciones de DB_TIENDA
    public class DB_TIENDA_Configuration : IEntityTypeConfiguration<DB_TIENDA>
    {
        public void Configure(EntityTypeBuilder<DB_TIENDA> builder)
        {

            builder.ToTable("DB_TIENDA");

            builder.HasKey(e => e.ID_TIENDA);

            builder.HasIndex(t => new { t.SUCURSAL, t.DIRECCION })
            .IsUnique();

            builder.Property(e => e.SUCURSAL)
                .IsRequired()
                .HasMaxLength(60);
            builder.Property(e => e.DIRECCION)
                .IsRequired()
                .HasMaxLength(100);


        }
    }
}
