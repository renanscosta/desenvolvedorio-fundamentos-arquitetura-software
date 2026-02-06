using System;
using DesignPatterns.Behavorial.Command.Desafio.Command;

namespace DesignPatterns.Behavorial.Command.Desafio.Invoker;

public class AdminPanel
{
    private readonly Stack<ICommand> _commandHistory = new Stack<ICommand>();
    //private readonly Stack<ICommand> _redoStack = new Stack<ICommand>();
    public void Execute(ICommand command)
    {
        Console.WriteLine("Executando Invoker...");
        command.Execute();
        _commandHistory.Push(command);
    }


    public void Undo()
    {
        if (_commandHistory.Count > 0)
        {
            var command = _commandHistory.Pop();
            command.Undo();
        }
    }
}
