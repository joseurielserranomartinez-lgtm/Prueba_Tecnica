using Examen.API.ApiDtos;
using Examen.Business.Dtos;
using System.Runtime.CompilerServices;

namespace Examen.API.Mappers
{
    //Mapeo de Clientes Articulos en API
    public static class Clientes_ArticulosMappers
    {
        //Api -> Service 
        public static Clientes_ArticulosDto ToDto(this Clientes_ArticulosApiDto api)
        {
            return new Clientes_ArticulosDto
            {
                ID_CLIENTE_ARTICULO = api.ID_CLIENTE_ARTICULO,
                ID_CLIENTE = api.ID_CLIENTE,
                ID_ARTICULO = api.ID_ARTICULO,
                FECHA = api.FECHA,
                CANTIDAD = api.CANTIDAD,
                ESTATUS_VENTA = api.ESTATUS_VENTA
            };
        }

        //Service ->Api
        public static Clientes_ArticulosApiDto ToApiDto(this Clientes_ArticulosDto dto)
        {
            return new Clientes_ArticulosApiDto
            {
                ID_CLIENTE_ARTICULO = dto.ID_CLIENTE_ARTICULO,
                ID_CLIENTE = dto.ID_CLIENTE,
                ID_ARTICULO = dto.ID_ARTICULO,
                FECHA = dto.FECHA,
                CANTIDAD = dto.CANTIDAD,
                ESTATUS_VENTA = dto.ESTATUS_VENTA,
                ARTICULO = dto.ARTICULO
            };
        }
    }
}
