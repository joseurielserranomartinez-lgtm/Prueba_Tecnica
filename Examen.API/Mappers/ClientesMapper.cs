using Examen.Business.Dtos;
using Examen.API.ApiDtos;

namespace Examen.API.Mappers
{
    //Mappeo de clientes en API
    public static class ClientesMapper
    {
        //API -> Service
        public static ClientesDto ToDto(this ClienteApiDto api)
        {
            return new ClientesDto
            {
                ID_CLIENTE = api.ID_CLIENTE,
                NOMBRE = api.NOMBRE,
                APELLIDO_P = api.APELLIDO_P,
                APELLIDO_M = api.APELLIDO_M,
                DIRECCION = api.DIRECCION,
                ID_USUARIO = api.ID_USUARIO,
                USUARIO = api.USUARIO
            };
        }

        //Service -> API
        public static ClienteApiDto ToApiDto(this ClientesDto dto)
        {
            return new ClienteApiDto
            {
                ID_CLIENTE = dto.ID_CLIENTE,
                NOMBRE = dto.NOMBRE,
                APELLIDO_P = dto.APELLIDO_P,
                APELLIDO_M = dto.APELLIDO_M,
                DIRECCION = dto.DIRECCION,
                ID_USUARIO = dto.ID_USUARIO,
                USUARIO = dto.USUARIO
            };
        }
    }
}
