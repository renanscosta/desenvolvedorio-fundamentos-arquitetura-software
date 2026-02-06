using System;

namespace DesignPatterns.Creational.FactoryMethod.BancoDeDados;

public class SqlServerConector : DbConnector
{
    public SqlServerConector(string connectionString) : base(connectionString)
    {
    }

    public override Connection Connect()
    {
        var connection = new Connection(ConnectionString);
        connection.Open();
        return connection;
    }
}
