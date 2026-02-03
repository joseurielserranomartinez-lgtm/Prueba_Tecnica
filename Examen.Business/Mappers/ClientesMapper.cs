using Examen.Business.Dtos;
using Examen.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Examen.Business.Mappers
{
    //Mapeo de CLientes en Businnes 
    public static class ClientesMapper
    {
        //Service -> Entity 
        public static DB_CLIENTES ToEntity(this ClientesDto dto)
        {
            return new DB_CLIENTES
            {
                ID_CLIENTE = dto.ID_CLIENTE,
                NOMBRE = dto.NOMBRE,
                APELLIDO_P = dto.APELLIDO_P,
                APELLIDO_M = dto.APELLIDO_M,
                DIRECCION = dto.DIRECCION,
                ID_USUARIO = dto.ID_USUARIO
            };
        }

        //Service -> Entity Usuario 
        public static DB_USUARIOS ToEntityUsuario(this ClientesDto dto, string Password ) //Mapeo para el usuario que esta relacionado al cliente
        {
            return new DB_USUARIOS
            {
                ID_USUARIO = dto.ID_USUARIO,
                USUARIO = dto.USUARIO,
                PASSWORD_HASH = Password,
                ROL = "Cliente"
            };
        }

        //Entity -> Service
        public static ClientesDto ToDto(this DB_CLIENTES entity)
        {
            return new ClientesDto
            {
                ID_CLIENTE = entity.ID_CLIENTE,
                NOMBRE = entity.NOMBRE,
                APELLIDO_P = entity.APELLIDO_P,
                APELLIDO_M = entity.APELLIDO_M,
                DIRECCION = entity.DIRECCION,
                ID_USUARIO = entity.ID_USUARIO,
                USUARIO = entity.USUARIOS.USUARIO
            };
        }
    }
}
