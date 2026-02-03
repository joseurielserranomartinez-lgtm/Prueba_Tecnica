using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Examen.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Examen.Data.Persistence.Configurations
{
    //Configuraciones para DB_CLIENTES
    public class DB_CLIENTES_Configuration : IEntityTypeConfiguration<DB_CLIENTES>
    {
        public void Configure(EntityTypeBuilder<DB_CLIENTES> builder)
        {
            builder.ToTable("DB_CLIENTES");

            builder.HasKey(e => e.ID_CLIENTE);

            builder.Property(e => e.NOMBRE)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.APELLIDO_P)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(e => e.APELLIDO_M)
                .HasMaxLength(50);
            builder.Property(e => e.DIRECCION)
                .IsRequired()
                .HasMaxLength(100);                       


            //Relacion con Usuarios
            builder.HasOne(c => c.USUARIOS)
                .WithOne(u => u.CLIENTE)
                .HasForeignKey<DB_CLIENTES>(c => c.ID_USUARIO)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
