using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Business.Dtos;
using Examen.Business.Shared;

namespace Examen.Business.Interfaces.Services
{
    //Interfaz para el service Usuarios
    public interface IUsuariosService
    {
        //Metodos              
        Task<ServiceResult> UpdateUsuario(UsuariosDto usuario);     
    }
}
