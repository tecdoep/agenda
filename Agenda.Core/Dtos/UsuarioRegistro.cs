using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Dtos;

public class UsuarioRegistro
{

    [Required(ErrorMessage = "El {0} es requerido")]
    public required string usuario { get; set; }
    
    [Required(ErrorMessage = "El {0} es requerido")]
    [StringLength(10, ErrorMessage = "El {0} debe ser maximo 10 letras y minimo 6", MinimumLength = 6)]
    public required string password { get; set; }
    
    [Required(ErrorMessage = "El {0} es requerido")]
    public required string nombre { get; set; }
    
    [Required(ErrorMessage = "El {0} es requerido")]
    public required string correo { get; set; }
    
    [Required(ErrorMessage = "El {0} es requerido")]
    [StringLength(10, ErrorMessage = "El {0} debe ser a 10 digitos")]
    public required string telefono { get; set; }
    
    [Required(ErrorMessage = "El {0} es requerido")]
    public required int rol_id { get; set; }    


}
