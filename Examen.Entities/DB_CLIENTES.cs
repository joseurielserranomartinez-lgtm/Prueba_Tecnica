using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Entities
{
    //Entidad para Clientes
    public class DB_CLIENTES
    {
        public int ID_CLIENTE { get; set; }
        public string NOMBRE { get; set; } = string.Empty;
        public string APELLIDO_P { get; set; } = string.Empty;
        public string? APELLIDO_M { get; set; } 
        public string DIRECCION { get; set; } = string.Empty;       
        
        //Relacion con usuarios 1 a 1
        public int ID_USUARIO { get; set; }
        public DB_USUARIOS USUARIOS { get; set; } = null!;

        //Relacion con articulos M a M
        public ICollection<DB_CLIENTES_ARTICULOS> CLIENTES_ARTICULOS { get; set; } = new List<DB_CLIENTES_ARTICULOS>();
    }
}
