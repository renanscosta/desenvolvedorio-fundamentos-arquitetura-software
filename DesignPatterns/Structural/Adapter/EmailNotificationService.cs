using System;

namespace DesignPatterns.Structural.Adapter;

public class EmailNotificationService : INotificationService
{
    public async Task SendAsync(string toEmail, string subject, string body)
    {
        Console.WriteLine($"📧 Enviando email para {toEmail}");
        Console.WriteLine($"   Assunto: {subject}");
        Console.WriteLine($"   Corpo: {body}");
        await Task.Delay(100); // Simula envio
    }
}
