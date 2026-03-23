using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Models;

namespace Agenda.Core.Extensions;

/// <summary>
/// Métodos de extensión para transformar Funcionario → DTOs
/// </summary>
public static class FuncionarioExtensions
{
    /// <summary>
    /// Transforma un Funcionario a FuncionarioSimpleDto
    /// </summary>
    public static FuncionarioSimpleDto ToSimpleDto(this Funcionario funcionario)
    {
        ArgumentNullException.ThrowIfNull(funcionario);

        return new FuncionarioSimpleDto
        {
            IdFuncionario = funcionario.IdFuncionario,
            NombreFuncionario = funcionario.NombreFuncionario,
            Cargo = funcionario.Cargo,
            TelFuncionario = funcionario.TelFuncionario
        };
    }

    /// <summary>
    /// Transforma una colección de Funcionarios a DTOs
    /// </summary>
    public static List<FuncionarioSimpleDto> ToSimpleDtoList(this IEnumerable<Funcionario> funcionarios)
    {
        return funcionarios.Select(f => f.ToSimpleDto()).ToList();
    }
}