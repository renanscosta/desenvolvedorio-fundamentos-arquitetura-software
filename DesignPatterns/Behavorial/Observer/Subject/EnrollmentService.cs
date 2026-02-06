using System;
using DesignPatterns.Behavorial.Observer.Observer;

namespace DesignPatterns.Behavorial.Observer.Subject;

public interface ISubject
{
    void RegisterObserver(IObserver observer);
    void RemoveObserver(IObserver observer);
    void NotifyObservers(StudentEnrollment enrollment);
}

public class EnrollmentService : ISubject
{
    private readonly List<IObserver> _observers = new();

    public void RegisterObserver(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers(StudentEnrollment enrollment)
    {
        foreach (var observer in _observers)
        {
            observer.Update(enrollment);
        }
    }

    public void EnrollStudent(string studentEmail, string courseName)
    {
        Console.WriteLine($"Matriculando {studentEmail} no curso {courseName}");

        var enrollment = new StudentEnrollment(studentEmail, courseName, DateTime.Now);

        NotifyObservers(enrollment);
    }
}
