using System;

namespace DesignPatterns.Structural.Facade;

public class CertificateIssueanceFacade : ICertificateIssueanceFacade
{
    private readonly CertificateValidator _validator;
    private readonly PdfCertificateGenerator _pdfGenerator;
    private readonly DigitalSignatureService _signer;
    private readonly QrCodeGenerator _qrGenerator;
    private readonly CertificateStorageService _storage;

    public CertificateIssueanceFacade(
        CertificateValidator validator,
        PdfCertificateGenerator pdfGenerator,
        DigitalSignatureService signer,
        QrCodeGenerator qrGenerator,
        CertificateStorageService storage)
    {
        _validator = validator;
        _pdfGenerator = pdfGenerator;
        _signer = signer;
        _qrGenerator = qrGenerator;
        _storage = storage;
    }
    public async Task<string> IssueCertificateAsync(StudentEnrollment enrollment, CertificateData data)
    {
        // PASSO 1: Validar
        var validation = _validator.Validate(enrollment);
        if (!validation.IsValid)
            throw new InvalidOperationException($"Validação falhou: {string.Join(", ", validation.Issues)}");

        // PASSO 2: Gerar PDF
        var pdfBytes = _pdfGenerator.GeneratePdf(data, enrollment);

        // PASSO 3: Assinar digitalmente
        var signedPdf = await _signer.SignDocumentAsync(pdfBytes);

        // PASSO 4: Gerar QR Code de verificação
        var verificationUrl = $"https://lms.com/verify/{data.CertificateId}";
        var qrCode = _qrGenerator.GenerateVerificationQrCode(verificationUrl);

        // PASSO 5: Combinar PDF + QR (simulado)
        var finalCertificate = CombinePdfAndQr(signedPdf, qrCode);

        // PASSO 6: Armazenar na cloud
        var blobUrl = await _storage.StoreAsync(finalCertificate, $"{data.CertificateId}.pdf");

        return blobUrl;
    }

    private byte[] CombinePdfAndQr(byte[] pdf, byte[] qr)
    {
        // Simula merge de PDF + QR
        return pdf; // Placeholder
    }
}
