namespace Agenda.Core.Models;

public class FuncionarioGestion
{
    public int IdFun { get; set; }  
    public int IDOrgano { get; set; }
    public string Funcionario { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
}
