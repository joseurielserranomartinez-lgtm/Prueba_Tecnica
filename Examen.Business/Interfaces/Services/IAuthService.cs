using Examen.Business.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Interfaces.Services
{
    //Interfaz para el servicio de autenticacion 
    public interface IAuthService
    {
        Task<AuthDto> LoginAsync(string usuario, string password);
    }
}
