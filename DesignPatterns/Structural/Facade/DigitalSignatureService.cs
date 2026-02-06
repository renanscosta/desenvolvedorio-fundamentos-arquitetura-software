using System;

namespace DesignPatterns.Structural.Facade;

public class DigitalSignatureService
{
    private readonly string _certificateThumbprint;

    public DigitalSignatureService(string certificateThumbprint)
    {
        _certificateThumbprint = certificateThumbprint;
    }

    public async Task<byte[]> SignDocumentAsync(byte[] document)
    {
        Console.WriteLine("Assinando digitalmente com certificado...");
        await Task.Delay(300); // Simula assinatura ICP-Brasil
        return document; // Retorna documento assinado
    }
}
