using System;

namespace DesignPatterns.Structural.Adapter.SendGrid;

public interface ISendgridNotificationService
{
    Task SendMessageAsync(SendGridMessage message);
}
