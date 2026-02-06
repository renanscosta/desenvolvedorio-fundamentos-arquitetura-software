using System;

namespace DesignPatterns.Structural.Facade;

public class PdfCertificateGenerator
{
    public byte[] GeneratePdf(CertificateData data, StudentEnrollment enrollment)
    {
        Console.WriteLine("📄 Gerando PDF do certificado...");
        // Simula geração complexa (iTextSharp)
        var pdfContent = $"CERTIFICADO\nNome: {data.StudentName}\nCurso: {data.CourseName}\nCarga: {data.TotalHours}h";
        return System.Text.Encoding.UTF8.GetBytes(pdfContent);
    }
}
