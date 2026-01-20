namespace Agenda.Core.Models;

public class Localidad
{
    public int IdLocalidad { get; set; }
    public string CveLoc { get; set; } = string.Empty;
    public int IdMunicipio { get; set; }
    public string Mun_Loc { get; set; } = string.Empty;
    public string NomLoc { get; set; } = string.Empty;
    public string POBTOT { get; set; } = string.Empty;
    public string POBMAS { get; set; } = string.Empty;
    public string POBFEM { get; set; } = string.Empty;
}
