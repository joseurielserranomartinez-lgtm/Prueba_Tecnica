using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Business.Dtos
{
    //Dto para devolver info de Auth
    public class AuthDto
    {
        public int ID { get; set; }
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? Rol { get; set; }
        public string? Error { get; set; }
     
    }
}
