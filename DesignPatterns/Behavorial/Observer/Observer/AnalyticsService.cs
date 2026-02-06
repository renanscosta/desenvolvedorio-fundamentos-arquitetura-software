using System;

namespace DesignPatterns.Behavorial.Observer.Observer;

public class AnalyticsService : IObserver
{
    public void Update(StudentEnrollment enrollment)
    {
        Console.WriteLine($"Registrando análise para {enrollment.StudentEmail}");
        Console.WriteLine($"   Curso: {enrollment.CourseName}, Data: {enrollment.EnrollmentDate}");
    }
}
