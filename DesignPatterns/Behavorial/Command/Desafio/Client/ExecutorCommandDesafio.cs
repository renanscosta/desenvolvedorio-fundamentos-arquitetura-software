using System;
using DesignPatterns.Behavorial.Command.Desafio.Command;
using DesignPatterns.Behavorial.Command.Desafio.ConcreteCommand;
using DesignPatterns.Behavorial.Command.Desafio.Invoker;
using DesignPatterns.Behavorial.Command.Desafio.Receiver;

namespace DesignPatterns.Behavorial.Command.Desafio.Client;

public class ExecutorCommandDesafio
{
    public static void Execute()
    {
        var invoker = new AdminPanel();

        var commands = new List<ICommand>
        {

        new AddStudentCommand(new StudentService(), "Renan"),
        new ActivateCourseCommand(new CourseService(), "Design Patterns"),
        new DeactivateCourseCommand(new CourseService(), "Design Patterns"),
        new RemoveStudentCommand(new StudentService(), "Renan")
        };

        foreach (var command in commands)
        {
            invoker.Execute(command);
        }
    }
}
