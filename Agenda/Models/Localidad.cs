namespace Agenda.Models;

public class Localidad
{
    public int IdLocalidad { get; set; }
    public string CveLoc { get; set; }
    public int IdMunicipio { get; set; }
    public string Mun_Loc { get; set; }
    public string NomLoc { get; set; }
    public string POBTOT { get; set; }
    public string POBMAS { get; set; }
    public string POBFEM { get; set; }
}
