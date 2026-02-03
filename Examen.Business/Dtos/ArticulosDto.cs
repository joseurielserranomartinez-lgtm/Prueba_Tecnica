using Examen.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Dtos
{
    //DTO de articulos para Service 
    public class ArticulosDto
    {
        public int ID_ARTICULO { get; set; }
        public string CODIGO { get; set; } = string.Empty;
        public string DESCRIPCION { get; set; } = string.Empty;
        public decimal PRECIO { get; set; }
        public string IMAGEN { get; set; } = string.Empty;
        public int STOCK { get; set; }
      
        //Relacion 
        public int ID_TIENDA { get; set; }      
        public string? TIENDA { get; set; }
    }
}
