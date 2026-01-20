using System.ComponentModel;

namespace Agenda.Core.Enums;

public enum TipoReporte
{
    [Description("Agenda")]
    Actividades,

    [Description("Agenda")]
    Agenda,

    [Description("Agenda")]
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