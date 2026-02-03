using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.API.ApiDtos
{
    //Dto de usuarios para API (Request - Response)
    //Data anatotation en validaciones 
    public class UsuarioApiDto
    {
        [Required]
        public int ID_USUARIO { get; set; }
        [Required]
        [MaxLength(50)]
        public string USUARIO { get; set; } = string.Empty;
        [Required]
        public string PASSWORD { get; set; } = string.Empty;
        [Required]
        [MaxLength(30)]
        public string ROL { get; set; } = string.Empty;
    }
}
