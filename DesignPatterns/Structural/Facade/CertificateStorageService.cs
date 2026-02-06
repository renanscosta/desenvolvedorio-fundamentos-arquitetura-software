using System;

namespace DesignPatterns.Structural.Facade;

public class CertificateStorageService
{
    private readonly string _containerName;

    public CertificateStorageService(string containerName)
    {
        _containerName = containerName;
    }

    public async Task<string> StoreAsync(byte[] certificateData, string fileName)
    {
        Console.WriteLine($"☁️ Armazenando no Azure Blob: {fileName}");
        await Task.Delay(150);
        return $"https://lms-blob.azure.com/{_containerName}/{fileName}";
    }
}
