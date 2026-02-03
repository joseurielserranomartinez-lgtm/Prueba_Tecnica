using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.API.ApiDtos
{
    //Dto de clientes articulos para API (Request - Response)
    //Data anotation para validaciones 
    public class Clientes_ArticulosApiDto
    {
        [Required]
        public int ID_CLIENTE_ARTICULO { get; set; }
        [Required]
        public int ID_CLIENTE { get; set; }
        [Required]
        public int ID_ARTICULO { get; set; }
        public string? ARTICULO { get; set; }
        [Required]
        public int CANTIDAD { get; set; }
        [Required]        
        public DateTime FECHA { get; set; }
        [Required]
        public bool ESTATUS_VENTA { get; set; }

    }
}
