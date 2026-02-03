using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Dtos
{
    //Dto de usuarios para service
    public class UsuariosDto
    {
        public int ID_USUARIO { get; set; }
        public string USUARIO { get; set; } = string.Empty;
        public string PASSWORD { get; set; } = string.Empty;
        public string ROL { get; set; } = string.Empty; 
    }
}
