using Examen.API.ApiDtos;
using Examen.Business.Dtos;

namespace Examen.API.Mappers
{
    //Mappeo de Usuario en API 
    public static class UsuarioMapper
    {
        //Api -> Service
        public static UsuariosDto ToDto(this UsuarioApiDto api)
        {
            return new UsuariosDto
            {
                ID_USUARIO = api.ID_USUARIO,
                USUARIO = api.USUARIO,
                PASSWORD = api.PASSWORD,
                ROL = api.ROL
            };
        }
    }
}
