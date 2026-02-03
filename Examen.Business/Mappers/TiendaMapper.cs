using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Entities;

namespace Examen.Business.Mappers
{
    //Mapeo de Tienda en Businnes
    public static class TiendaMapper
    {
        //Service -> Entity 
        public static DB_TIENDA ToEntity(this TiendaDto dto)
        {
            return new DB_TIENDA
            {
                ID_TIENDA = dto.ID_TIENDA,
                DIRECCION = dto.DIRECCION,
                SUCURSAL = dto.SUCURSAL
            };
        }

        //Entity -> Service 
        public static TiendaDto ToDto(this DB_TIENDA entity)
        {
            return new TiendaDto
            {
                ID_TIENDA = entity.ID_TIENDA,
                SUCURSAL = entity.SUCURSAL,
                DIRECCION = entity.DIRECCION
            };
        }
    }
}
