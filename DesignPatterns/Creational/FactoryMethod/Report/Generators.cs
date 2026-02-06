using System;

namespace DesignPatterns.Creational.FactoryMethod.Report;

public class PdfGenerator : ReportGenerator
{
    public override IReport CreateReport()
    {
        return new PdfReport();
    }
}
public class ExcelGenerator : ReportGenerator
{
    public override IReport CreateReport()
    {
        return new ExcelReport();
    }
}
public class HtmlGenerator : ReportGenerator
{
    public override IReport CreateReport()
    {
        return new HtmlReport();
    }
}
