using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Entities
{
    //Entidad para Usuarios
    public class DB_USUARIOS
    {
        public int ID_USUARIO { get; set; }
        public string USUARIO { get; set; } = string.Empty;
        public string PASSWORD_HASH { get; set; } = string.Empty;
        public string ROL { get; set; } = string.Empty; //Admin - Cliente

        //Relacion con clientes 1 a 1
        public DB_CLIENTES CLIENTE { get; set; } = null!;
    }
}
