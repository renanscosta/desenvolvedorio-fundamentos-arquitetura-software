using System;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Structural.Facade;

public class ExecutorFacade
{
    public static Task Execute()
    {
        using var scope = new ServiceCollection()
            .AddScoped<ICertificateIssueanceFacade, CertificateIssueanceFacade>()
            .AddScoped<CertificateValidator>()
            .AddScoped<PdfCertificateGenerator>()
            .AddScoped(sp =>
                new DigitalSignatureService("MinhaChavePrivadaSuperSecreta"))
            .AddScoped<QrCodeGenerator>()
            .AddScoped(sp =>
                new CertificateStorageService("lms-certificates"))
            .BuildServiceProvider()
            .CreateScope();


        var certificateFacade = scope.ServiceProvider.GetRequiredService<ICertificateIssueanceFacade>();
        var enrollment = new StudentEnrollment(
            StudentId: "student-123",
            AverageGrade: 9.5m,
            TotalHours: 120,
            CourseCompleted: true);
        var certificateData = new CertificateData(
            StudentName: "Renan Costa",
            CourseName: "Design Patterns em C#",
            TotalHours: 120,
            CertificateId: "cert-456");

        return certificateFacade.IssueCertificateAsync(enrollment, certificateData);
    }
}
