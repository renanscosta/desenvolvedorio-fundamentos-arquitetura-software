using System;

namespace DesignPatterns.Behavorial.Observer.Observer;

public class EmailObserver : IObserver
{
    public void Update(StudentEnrollment enrollment)
    {
        Console.WriteLine($"Enviando email para {enrollment.StudentEmail}");
        Console.WriteLine($"   Assunto: Bem-vindo ao {enrollment.CourseName}!");
    }
}

