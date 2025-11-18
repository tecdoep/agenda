namespace Agenda.Models;

public class Usuario
{
    public int id { get; set; }
    public string NombreUsuario { get; set; }
    public string Login { get; set; }
    public string Contraseña { get; set; }
    public Boolean Activo { get; set; }
    public DateTime FechaAlta { get; set; }

}
