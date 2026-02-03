using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.API.ApiDtos
{
    //Dto de cliente usuario para API (Request)
    //Data anotation en validaciones
    public class ClienteUsuarioCreateApiDto
    {
        [Required]
        public int ID_CLIENTE { get; set; }
        [Required]
        [MaxLength(50)]
        public string NOMBRE { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string APELLIDO_P { get; set; } = string.Empty;
        [MaxLength(50)]
        public string? APELLIDO_M { get; set; }
        [Required]
        [MaxLength(100)]
        public string DIRECCION { get; set; } = string.Empty;
        [Required]
        public int ID_USUARIO { get; set; }
        [Required]
        [MaxLength(50)]
        public string USUARIO { get; set; } = string.Empty;
        [Required]
        public string PASSWORD { get; set; } = string.Empty;
    }
}
