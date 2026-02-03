using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.API.ApiDtos
{
    //Dto de articulos para API (Request - Response)
    //Data Anotation para las validaciones del modelo en el Request 
    public class ArticulosApiDto
    {
        [Required]
        public int ID_ARTICULO { get; set; }
        [Required]
        [MaxLength(100)]
        public string CODIGO { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string DESCRIPCION { get; set; } = string.Empty;
        [Required]
        public decimal PRECIO { get; set; }
        [Required]
        [MaxLength(100)]
        [Url]
        public string IMAGEN { get; set; } = string.Empty;
        [Required]
        public int STOCK { get; set; }

        [Required]
        public int ID_TIENDA { get; set; }
        public string? TIENDA { get; set; }
    }
}
