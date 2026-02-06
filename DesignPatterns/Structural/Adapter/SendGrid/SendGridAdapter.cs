using System;

namespace DesignPatterns.Structural.Adapter.SendGrid;

public class SendGridAdapter : INotificationService
{
    private readonly ISendgridNotificationService _sendGridNotificationService;

    public SendGridAdapter(ISendgridNotificationService sendGridNotificationService)
    {
        _sendGridNotificationService = sendGridNotificationService;

    }
    public async Task SendAsync(string toEmail, string subject, string body)
    {
        var message = new SendGridMessage
        {
            To = toEmail,
            TemplateId = "d-1234567890abcdef1234567890abcdef",
            DynamicTemplateData = new Dictionary<string, string>
            {
                { "subject", subject },
                { "body", body }
            }
        };
        await _sendGridNotificationService.SendMessageAsync(message);
    }
}
