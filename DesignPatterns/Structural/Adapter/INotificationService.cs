using System;

namespace DesignPatterns.Structural.Adapter;

public interface INotificationService
{
    Task SendAsync(string toEmail, string subject, string body);
}
