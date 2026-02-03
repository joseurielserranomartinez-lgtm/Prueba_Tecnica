using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Entities;
using Examen.Business.Interfaces.Security;

namespace Examen.Business.Mappers
{
    //Mapper para crear Cliente y Usuario
    public static class ClienteUsuarioCreateMapper
    {
        //Service -> Entity Cliente
        public static DB_CLIENTES ToClienteEntity(this ClienteUsuarioCreateDto dto)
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
        public static DB_USUARIOS ToUsuarioEntity (this ClienteUsuarioCreateDto dto)
        {
            return new DB_USUARIOS
            {
                ID_USUARIO = dto.ID_USUARIO,
                USUARIO = dto.USUARIO,
                PASSWORD_HASH = dto.PASSWORD,
                ROL = "Cliente"
            };
        }
    }
}
