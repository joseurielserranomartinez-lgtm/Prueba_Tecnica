using Examen.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Data.Persistence.Configurations
{
    //Configuraciones para DB_USUARIOS
    public class DB_USUARIOS_Configuration : IEntityTypeConfiguration<DB_USUARIOS>
    {
        private readonly PasswordHasher<object> hasher = new();
        public void Configure(EntityTypeBuilder<DB_USUARIOS> builder)
        {
            builder.ToTable("DB_USUARIOS");

            builder.HasKey(e => e.ID_USUARIO);

            builder.HasIndex(e => e.USUARIO)
               .IsUnique();

            builder.Property(e => e.USUARIO)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.PASSWORD_HASH)
                .IsRequired();

            builder.Property(e => e.ROL)
                .IsRequired()
                .HasMaxLength(30)
                .HasComment("Administrador/Cliente");

            //Seed inicial
            //Usuario - Administrador

            builder.HasData(new DB_USUARIOS
            {
                ID_USUARIO = 1,
                USUARIO = "Administrador",
                PASSWORD_HASH = hasher.HashPassword(null, "Admin123!"),
                ROL = "Administrador"
            });
        }
    }
}
