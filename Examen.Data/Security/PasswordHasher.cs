using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Examen.Business.Interfaces.Security;

namespace Examen.Data.Security
{
    //Hasher y Verificar contraseñas mediante Identity
    public class PasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<object> hasher = new();
        public string HasherPassword(string pass)
        {            
            return hasher.HashPassword(null, pass);//Retorna la contraseña hasheada
        }
        public bool ValidPassword(string password, string hash)
        {
            //Retorna si la contraseña coincide con el hash
            return hasher.VerifyHashedPassword(null, hash, password) == PasswordVerificationResult.Success;
        }
    }
}
