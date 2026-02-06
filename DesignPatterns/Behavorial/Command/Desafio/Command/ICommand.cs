using System;

namespace DesignPatterns.Behavorial.Command.Desafio.Command;

public interface ICommand
{
    void Execute();
    void Undo();
}
