using Examen.Business.Dtos;
using Examen.Business.Interfaces.Repositories;
using Examen.Business.Interfaces.Security;
using Examen.Business.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Service
{
    //Servicios de Autenticacion
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _repo_usu;
        private readonly ITokenService _service_token;
        private readonly IPasswordHasher _passhasher;
        public AuthService(IUsuarioRepository repo_usu, ITokenService service_token, IPasswordHasher passhasher)
        {
            _repo_usu = repo_usu;
            _service_token = service_token;
            _passhasher = passhasher;
        }

        public async Task<AuthDto> LoginAsync(string usuario, string password)
        {
            //Busca el usuario 
            var user = await _repo_usu.GetByUserAsync(usuario);

            //Valida su existencia
            if (user == null)
                return new AuthDto
                {
                    ID  = 0,
                    Success = false,
                    Error = "El Usuario no existe",
                    Rol = null,
                    Token = null
                };

            //Valida la contraseña
            if (!_passhasher.ValidPassword(password, user.PASSWORD_HASH))
                return new AuthDto
                {
                    ID = 0,
                    Success = false,
                    Error = "La contraseña no es correcta",
                    Rol = null,
                    Token = null
                };

            //Valida el rol del usuario para saber si enviar el id del cliente o del usuario al token
            var id = (user.ROL == "Administrador") ? user.ID_USUARIO : await _repo_usu.GetClienteByIdUser(user.ID_USUARIO);
            if (id == 0)
                id = user.ID_USUARIO;

            
            var token = _service_token.GenerarToken(user, id);//Crea el token

            //Retorna el Token y sus datos 
            return new AuthDto
            {
                ID = id,
                Success = true,
                Error = null,
                Rol = user.ROL,
                Token = token
            };
        }
    }
}
