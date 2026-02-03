using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Interfaces.Security
{
    //Interfaz para hashear contraseñas
    public interface IPasswordHasher
    {
        //Metodos
        string HasherPassword(string pass);
        bool ValidPassword(string password, string hash);
    }
}
