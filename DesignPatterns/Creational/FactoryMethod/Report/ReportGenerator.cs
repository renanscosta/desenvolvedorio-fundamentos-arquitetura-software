using System;

namespace DesignPatterns.Creational.FactoryMethod.Report;

public abstract class ReportGenerator
{
    public abstract IReport CreateReport();
    public void GenerateReportAsync()
    {
        var report = CreateReport(); // <- Factory Method chamado aqui!

        Console.WriteLine($"Gerando relatório {report.FileExtension}...");
        report.Generate();
    }


}
