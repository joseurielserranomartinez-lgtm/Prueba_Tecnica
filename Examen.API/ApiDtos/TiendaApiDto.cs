using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.API.ApiDtos
{
    //Dto de tienda para API (Request - Response)
    //Data anotation en validaciones 
    public class TiendaApiDto
    {
        [Required]
        public int ID_TIENDA { get; set; }
        [Required]
        [MaxLength(60)]
        public string SUCURSAL { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string DIRECCION { get; set; } = string.Empty;
    }
}
