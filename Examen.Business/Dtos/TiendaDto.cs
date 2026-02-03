using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Dtos
{
    //Dto de tienda para service 
    public class TiendaDto
    {
        public int ID_TIENDA { get; set; }
        public string SUCURSAL { get; set; } = string.Empty;
        public string DIRECCION { get; set; } = string.Empty;
    }
}
