using Examen.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Dtos
{
    //Dto de Clientes Articulos para service 
    public class Clientes_ArticulosDto
    {
        public int ID_CLIENTE_ARTICULO { get; set; }
        public int ID_CLIENTE { get; set; }         
        public int ID_ARTICULO { get; set; }        
        public int CANTIDAD { get; set; }
        public DateTime FECHA { get; set; }
        public bool ESTATUS_VENTA { get; set; } 
        public string? ARTICULO { get; set; }
    }
}
