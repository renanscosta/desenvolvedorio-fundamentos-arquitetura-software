using System;

namespace DesignPatterns.Creational.FactoryMethod.Report;

public class ExecutorFactoryMethodReport
{
    public static void Execute()
    {
        ReportGenerator pdfGenerator = new PdfGenerator();
        pdfGenerator.GenerateReportAsync();

        ReportGenerator excelGenerator = new ExcelGenerator();
        excelGenerator.GenerateReportAsync();

        ReportGenerator htmlGenerator = new HtmlGenerator();
        htmlGenerator.GenerateReportAsync();
    }
}
