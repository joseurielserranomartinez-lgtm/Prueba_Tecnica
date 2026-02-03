using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Entities
{
    //Entidad Clientes_Articulos de relacion Clientes - Articulos
    public class DB_CLIENTES_ARTICULOS
    {
        public int ID_CLIENTE_ARTICULO { get; set; }
        //Relacion cliente
        public int ID_CLIENTE { get; set; }
        public DB_CLIENTES CLIENTE { get; set; } = null!;
        //Relacion Articulo 
        public int ID_ARTICULO { get; set; }
        public DB_ARTICULOS ARTICULO { get; set; } = null!;
        public int CANTIDAD { get; set; }
        public DateTime FECHA { get; set; }
        public bool ESTATUS_VENTA { get; set; } //TRUE - VENDIDA, FALSE - PENDIENTE
    }
}
