using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Interfaces.Services;
using Examen.Business.Dtos;
using Examen.Business.Shared;
using Examen.Business.Interfaces.Repositories;
using Examen.Entities;
using Examen.Business.Interfaces.Security;

namespace Examen.Business.Service
{
    //Servicios de Usuarios
    public class UsuariosService : IUsuariosService
    {
        private readonly IUsuarioRepository _repo;
        private readonly IPasswordHasher _passwordHasher;

        public UsuariosService(IUsuarioRepository repo, IPasswordHasher passwordHasher)
        {
            _repo = repo;
            _passwordHasher = passwordHasher;
        }

        public async Task<ServiceResult> UpdateUsuario(UsuariosDto usuario)
        {
            var user = await _repo.GetByIdAsync(usuario.ID_USUARIO);//Valida la existencia del usuario
            if (user == null) return ServiceResult.Fail(ErrorStatus.NotFound, "El usuario no existe");

            user.PASSWORD_HASH = _passwordHasher.HasherPassword(usuario.PASSWORD);

            //Valida e indica el estado de la operacion
            if (await _repo.UpdateAsync(user))
            {
                return ServiceResult.Ok();
            }
            else
            {
                return ServiceResult.Fail(ErrorStatus.Error, "Ocurrio un error al cambiar la contraseña");
            }
        }

    }

}
