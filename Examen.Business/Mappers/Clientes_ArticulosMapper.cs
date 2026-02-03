using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Entities;

namespace Examen.Business.Mappers
{
    //Mapeo de Clientes Articulos en Bussines
    public static class Clientes_ArticulosMapper
    {
        //Service -> Entity
        public static DB_CLIENTES_ARTICULOS ToEntity(this Clientes_ArticulosDto dto)
        {
            return new DB_CLIENTES_ARTICULOS
            {
                ID_CLIENTE_ARTICULO = dto.ID_CLIENTE_ARTICULO,
                ID_CLIENTE = dto.ID_CLIENTE,
                ID_ARTICULO = dto.ID_ARTICULO,
                CANTIDAD = dto.CANTIDAD,
                ESTATUS_VENTA = dto.ESTATUS_VENTA,
                FECHA = dto.FECHA
            };
        }

        //Entity -> Service 
        public static Clientes_ArticulosDto ToDto(this DB_CLIENTES_ARTICULOS entity)
        {
            return new Clientes_ArticulosDto
            {
                ID_CLIENTE_ARTICULO = entity.ID_CLIENTE_ARTICULO,
                ID_CLIENTE = entity.ID_CLIENTE,
                ID_ARTICULO = entity.ID_ARTICULO,
                CANTIDAD = entity.CANTIDAD,
                ESTATUS_VENTA = entity.ESTATUS_VENTA,
                FECHA = entity.FECHA,
                ARTICULO = entity.ARTICULO.DESCRIPCION
            };
        }
    }
}
