using Examen.API.ApiDtos;
using Examen.Business.Dtos;

namespace Examen.API.Mappers
{
    //Mappeo de Articulos en API
    public static class ArticulosMapper
    {
        // API -> Service
        public static ArticulosDto ToDto(this ArticulosApiDto api)
        {
            return new ArticulosDto
            {
                ID_ARTICULO = api.ID_ARTICULO,
                CODIGO = api.CODIGO,
                DESCRIPCION = api.DESCRIPCION,
                PRECIO = api.PRECIO,
                IMAGEN = api.IMAGEN,
                STOCK = api.STOCK,
                ID_TIENDA = api.ID_TIENDA              
            };
        }

        // Service -> API
        public static ArticulosApiDto ToApiDto(this ArticulosDto dto)
        {
            return new ArticulosApiDto
            {
                ID_ARTICULO = dto.ID_ARTICULO,
                CODIGO = dto.CODIGO,
                DESCRIPCION = dto.DESCRIPCION,
                PRECIO = dto.PRECIO,
                IMAGEN = dto.IMAGEN,
                STOCK = dto.STOCK,
                ID_TIENDA = dto.ID_TIENDA,
                TIENDA = dto.TIENDA
            };
        }
    }
}
