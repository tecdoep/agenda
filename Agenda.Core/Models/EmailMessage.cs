namespace Agenda.Core.Models;

public class EmailMessage
{
    public string[] To { get; set; } = Array.Empty<string>();
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public Dictionary<string, string>? TemplateData { get; set; }
}
