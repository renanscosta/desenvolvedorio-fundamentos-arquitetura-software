using System;

namespace DesignPatterns.Behavorial.Command.Desafio.Receiver;

public class CourseService
{
    private readonly Dictionary<string, bool> _courses = new()
    {
        ["DDD"] = true,
        ["Clean Arch"] = true
    };

    public void ActivateCourse(string courseName)
    {
        _courses[courseName] = true;
        Console.WriteLine($"Curso {courseName} ativado");
    }

    public void DeactivateCourse(string courseName)
    {
        _courses[courseName] = false;
        Console.WriteLine($"Curso {courseName} desativado");
    }

    public Dictionary<string, bool> GetCourses() => _courses;
}
