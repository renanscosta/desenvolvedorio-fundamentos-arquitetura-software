using System;
using DesignPatterns.Structural.Adapter.SendGrid;

namespace DesignPatterns.Structural.Adapter;

public class ExecutorAdapter
{
    public static async Task Execute()
    {
        var emailService = new EmailNotificationService();
        var notificationService = new NotificationService(emailService);

        var sendGridNotification = new SendGridAdapter(new SendGridClient(Guid.NewGuid().ToString()));
        var notificationServiceWithSendGrid = new NotificationService(sendGridNotification);

        await notificationService.SendEnrollmentConfirmationAsync("aluno@lms.com", "DDD Avançado");
        await notificationService.SendGradeNotificationAsync("aluno@lms.com", "DDD Avançado", 9.5m);

        Console.WriteLine("\n--- Usando SendGrid via Adapter ---\n");

        await notificationServiceWithSendGrid.SendEnrollmentConfirmationAsync("aluno@lms.com", "DDD Avançado");
        await notificationServiceWithSendGrid.SendGradeNotificationAsync("aluno@lms.com", "DDD Avançado", 9.5m);
    }
}
