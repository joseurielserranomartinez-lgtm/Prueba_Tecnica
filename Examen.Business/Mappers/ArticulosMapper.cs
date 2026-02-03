using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Entities;

namespace Examen.Business.Mappers
{
    //Mapeo de Articulos en Business
    public static class ArticulosMapper
    {
        //Service -> Entity
        public static DB_ARTICULOS ToEntity(this ArticulosDto dto)
        {
            return new DB_ARTICULOS
            {
                ID_ARTICULO = dto.ID_ARTICULO,
                CODIGO = dto.CODIGO,
                DESCRIPCION = dto.DESCRIPCION,
                ID_TIENDA = dto.ID_TIENDA,
                IMAGEN = dto.IMAGEN,
                PRECIO = dto.PRECIO,
                STOCK = dto.STOCK                
            };
        }


        //Entity -> Service
        public static ArticulosDto ToDto(this DB_ARTICULOS entity)
        {
            return new ArticulosDto
            {
                ID_ARTICULO = entity.ID_ARTICULO,
                CODIGO = entity.CODIGO,
                DESCRIPCION = entity.DESCRIPCION,
                ID_TIENDA = entity.ID_TIENDA,
                IMAGEN = entity.IMAGEN,
                PRECIO = entity.PRECIO,
                STOCK = entity.STOCK,
                TIENDA = entity.TIENDA.SUCURSAL
            };
        }
    }
}
