using System.ComponentModel;

namespace Agenda.Enums;
public enum TipoReporte
{
    [Description("Bitácora")]
    Actividades,

    [Description("Agenda")]
    Agenda,

    [Description("Reporte General")]
    General

}

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                           .FirstOrDefault() as DescriptionAttribute;
        return attribute?.Description ?? value.ToString();
    }
}