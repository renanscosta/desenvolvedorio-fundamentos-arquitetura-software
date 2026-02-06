using System;
using DesignPatterns.Behavorial.Command.Desafio.Command;
using DesignPatterns.Behavorial.Command.Desafio.Receiver;

namespace DesignPatterns.Behavorial.Command.Desafio.ConcreteCommand;

public class DeactivateCourseCommand : ICommand
{
    private readonly CourseService _service;
    private readonly string _courseName;

    public DeactivateCourseCommand(CourseService service, string courseName)
    {
        _service = service;
        _courseName = courseName;
    }

    public void Execute()
    {
        _service.DeactivateCourse(_courseName);
    }

    public void Undo()
    {
        _service.ActivateCourse(_courseName);
    }
}

