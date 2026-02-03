using Examen.API.ApiDtos;
using Examen.Business.Dtos;
using System.Linq.Expressions;

namespace Examen.API.Mappers
{
    //Mapper de Tienda en API
    public static class TiendaMapper
    {
        //Api -> Service
        public static TiendaDto ToDto(this TiendaApiDto api)
        {
            return new TiendaDto
            {
                ID_TIENDA = api.ID_TIENDA,
                DIRECCION = api.DIRECCION,
                SUCURSAL = api.SUCURSAL
            };
        }

        //Service -> Api
        public static TiendaApiDto ToApiDto(this TiendaDto dto)
        {
            return new TiendaApiDto
            {
                ID_TIENDA = dto.ID_TIENDA,
                SUCURSAL = dto.SUCURSAL,
                DIRECCION = dto.DIRECCION
            };
        }
    }
}
