using System;

namespace DesignPatterns.Creational.FactoryMethod.BancoDeDados;

// Produto Abstrato. Define a interface dos objetos que o Factory Method cria.
// também poderá ser considerado como Factory Method nas subclasses concretas.
public abstract class DbConnector
{
    protected string ConnectionString { get; set; }

    protected DbConnector(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public abstract Connection Connect();
}
