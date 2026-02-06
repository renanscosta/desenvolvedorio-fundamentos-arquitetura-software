using System;

namespace DesignPatterns.Structural.Adapter.SendGrid;

public class SendGridClient : ISendgridNotificationService
{
    private readonly string ApiKey;
    public SendGridClient(string apiKey)
    {
        ApiKey = apiKey;
    }
    public async Task SendMessageAsync(SendGridMessage message)
    {
        Console.WriteLine($"SendGrid: Enviando via API Key {ApiKey}");
        Console.WriteLine($"   Para: {message.To}");
        Console.WriteLine($"   TemplateId: {message.TemplateId}");
        foreach (var data in message.DynamicTemplateData)
        {
            Console.WriteLine($"   {data.Key}: {data.Value}");
        }
        await Task.Delay(200);
    }
}
