using System;

namespace DesignPatterns.Behavorial.Observer.Observer;

public class PointsService : IObserver
{
    public void Update(StudentEnrollment enrollment)
    {
        Console.WriteLine($"Adicionando pontos para {enrollment.StudentEmail}");
        Console.WriteLine($"   Curso: {enrollment.CourseName}, Pontos: 10");
    }
}