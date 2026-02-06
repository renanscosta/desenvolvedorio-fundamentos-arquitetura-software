using System;
using DesignPatterns.Behavorial.Command.Desafio.Command;
using DesignPatterns.Behavorial.Command.Desafio.Invoker;

namespace DesignPatterns.Behavorial.Command.Desafio.ConcreteCommand;

public class AddStudentCommand : ICommand
{
    private readonly StudentService _service;
    private readonly string _studentName;

    public AddStudentCommand(StudentService service, string studentName)
    {
        _service = service;
        _studentName = studentName;
    }

    public void Execute()
    {

        _service.AddStudent(_studentName);
    }

    public void Undo()
    {
        _service.RemoveStudent(_studentName);
    }
}
