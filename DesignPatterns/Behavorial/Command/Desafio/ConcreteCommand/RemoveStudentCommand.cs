using System;
using DesignPatterns.Behavorial.Command.Desafio.Command;
using DesignPatterns.Behavorial.Command.Desafio.Invoker;

namespace DesignPatterns.Behavorial.Command.Desafio.ConcreteCommand;

public class RemoveStudentCommand : ICommand
{
    private readonly StudentService _service;
    private readonly string _studentName;

    public RemoveStudentCommand(StudentService service, string studentName)
    {
        _service = service;
        _studentName = studentName;
    }
    public void Execute()
    {
        Console.WriteLine("Executando RemoveStudentCommand...");
        _service.RemoveStudent(_studentName);
    }

    public void Undo()
    {
        _service.AddStudent(_studentName);
    }
}
