using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Entities
{
    //Entidad para Articulos 
    public class DB_ARTICULOS
    {
        public int ID_ARTICULO { get; set; }
        public string CODIGO { get; set; } = string.Empty;
        public string DESCRIPCION { get; set; } = string.Empty;
        public decimal PRECIO { get; set; }
        public string IMAGEN { get; set; } = string.Empty;
        public int STOCK { get; set; }

        //Relacion con tienda M a 1
        public int ID_TIENDA { get; set; }
        public DB_TIENDA TIENDA { get; set; } = null!;

        //Relacion con clientes M a M
        public ICollection<DB_CLIENTES_ARTICULOS> CLIENTES_ARTICULOS { get; set; } = new List<DB_CLIENTES_ARTICULOS>();
    }
}
