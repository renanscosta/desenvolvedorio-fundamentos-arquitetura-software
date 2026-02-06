using System;

namespace DesignPatterns.Creational.FactoryMethod.Report;

public interface IReport
{
    void Generate();
    string FileExtension { get; }
}

public class PdfReport : IReport
{
    public string FileExtension => ".pdf";

    public void Generate()
    {
        Console.WriteLine("Generating PDF report...");
    }
}
public class ExcelReport : IReport
{
    public string FileExtension => ".xlsx";

    public void Generate()
    {
        Console.WriteLine("Generating Excel report...");
    }
}
public class HtmlReport : IReport
{
    public string FileExtension => ".html";

    public void Generate()
    {
        Console.WriteLine("Generating HTML report...");
    }
}
