using System;

namespace DesignPatterns.Structural.Adapter;

public class NotificationService
{
    private readonly INotificationService _emailService;

    public NotificationService(INotificationService emailService)
    {
        _emailService = emailService;
    }

    public async Task SendEnrollmentConfirmationAsync(string studentEmail, string courseName)
    {
        var notification = new Notification(
            studentEmail,
            "Matrícula Confirmada!",
            $"Sua matrícula no curso '{courseName}' foi confirmada!"
        );

        await _emailService.SendAsync(notification.ToEmail, notification.Subject, notification.Body);
    }

    public async Task SendGradeNotificationAsync(string studentEmail, string courseName, decimal grade)
    {
        var notification = new Notification(
            studentEmail,
            "Nota Lançada",
            $"Sua nota {grade} no curso '{courseName}' foi lançada."
        );

        await _emailService.SendAsync(notification.ToEmail, notification.Subject, notification.Body);
    }
}
