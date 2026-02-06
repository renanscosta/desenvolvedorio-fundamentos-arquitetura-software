using System;

namespace DesignPatterns.Structural.Facade;

public class QrCodeGenerator
{
    public byte[] GenerateVerificationQrCode(string verificationUrl)
    {
        Console.WriteLine($"🔲 Gerando QR Code para: {verificationUrl}");
        // Simula QrCode.Net
        var qrData = $"QR: {verificationUrl}";
        return System.Text.Encoding.UTF8.GetBytes(qrData);
    }
}
