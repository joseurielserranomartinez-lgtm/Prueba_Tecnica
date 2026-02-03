using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Entities
{
    //Entidad para Tienda
    public class DB_TIENDA
    {
        public int ID_TIENDA { get; set; }
        public string SUCURSAL { get; set; } = string.Empty;
        public string DIRECCION { get; set; } = string.Empty;

        //Relacion con articulos 1 a M
        public ICollection<DB_ARTICULOS> ARTICULOS { get; set; } = new List<DB_ARTICULOS>();
    }
}
