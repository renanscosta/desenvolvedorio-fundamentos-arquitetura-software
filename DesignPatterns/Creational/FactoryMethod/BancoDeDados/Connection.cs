using System;

namespace DesignPatterns.Creational.FactoryMethod.BancoDeDados;

public class Connection
{
    public string ConnectionString { get; }
    public bool Opened { get; private set; }

    public Connection(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public void ExecuteCommand(string command)
    {
        if (!Opened)
        {
            throw new InvalidOperationException("Connection is not open.");
        }

        Console.WriteLine($"Executing command: {command}");
    }

    public void Close()
    {
        Opened = false;
        Console.WriteLine("Connection closed.");
    }

    public void Open()
    {
        Opened = true;
        Console.WriteLine($"Connection opened with connection string: {ConnectionString}");
    }
}
