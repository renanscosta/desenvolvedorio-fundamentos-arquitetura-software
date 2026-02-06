using System;

namespace DesignPatterns.Structural.Facade;

public class CertificateValidator
{
    public ValidationResult Validate(StudentEnrollment enrollment)
    {
        var issues = new List<string>();

        if (enrollment.TotalHours < 40)
            issues.Add("Horas insuficientes");
        if (enrollment.AverageGrade < 7.0m)
            issues.Add("Média abaixo de 7.0");
        if (!enrollment.CourseCompleted)
            issues.Add("Curso não concluído");

        return new ValidationResult
        {
            IsValid = !issues.Any(),
            Issues = issues
        };
    }

}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Issues { get; set; } = new();
}