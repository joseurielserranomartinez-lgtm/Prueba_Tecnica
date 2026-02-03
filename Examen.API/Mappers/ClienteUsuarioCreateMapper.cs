using Examen.API.ApiDtos;
using Examen.Business.Dtos;

namespace Examen.API.Mappers
{
    //Mapeo de cliente nuevo en API
    public static class ClienteUsuarioCreateMapper
    {
        //API -> Service 
        public static ClienteUsuarioCreateDto ToDto(this ClienteUsuarioCreateApiDto api)
        {
            return new ClienteUsuarioCreateDto
            {
                ID_CLIENTE = api.ID_CLIENTE,
                NOMBRE = api.NOMBRE,
                APELLIDO_P = api.APELLIDO_P,
                APELLIDO_M = api.APELLIDO_M,
                DIRECCION = api.DIRECCION,
                ID_USUARIO = api.ID_USUARIO,
                USUARIO = api.USUARIO,
                PASSWORD = api.PASSWORD
            };
        }
    }
}
