using Examen.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Interfaces.Security
{
    //Interfaz para el servicio de Token
    public interface ITokenService
    {
        string GenerarToken(DB_USUARIOS usuario, int id);
    }
}
