using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Dtos
{
    //DTO de clientes para service
    public class ClientesDto
    {
        public int ID_CLIENTE { get; set; }
        public string NOMBRE { get; set; } = string.Empty;
        public string APELLIDO_P { get; set; } = string.Empty;
        public string? APELLIDO_M { get; set; }
        public string DIRECCION { get; set; } = string.Empty;

        //Relacion
        public int ID_USUARIO { get; set; }
        public string USUARIO { get; set; } = string.Empty;
    }
}
