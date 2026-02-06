using System;

namespace DesignPatterns.Structural.Adapter.SendGrid;

public class SendGridMessage
{
    public string To { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty; // SendGrid usa TEMPLATES!
    public Dictionary<string, string> DynamicTemplateData { get; set; } = new();
}
