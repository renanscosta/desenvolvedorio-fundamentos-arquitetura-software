using System;
using DesignPatterns.Behavorial.Command.Desafio.Command;
using DesignPatterns.Behavorial.Command.Desafio.Receiver;

namespace DesignPatterns.Behavorial.Command.Desafio.ConcreteCommand;

public class ActivateCourseCommand : ICommand
{
    private readonly CourseService _service;
    private readonly string _courseName;

    public ActivateCourseCommand(CourseService service, string courseName)
    {
        _service = service;
        _courseName = courseName;
    }

    public void Execute()
    {
        Console.WriteLine("Executando ActivateCourseCommand...");
        _service.ActivateCourse(_courseName);
    }

    public void Undo()
    {
        _service.DeactivateCourse(_courseName);
    }
}
