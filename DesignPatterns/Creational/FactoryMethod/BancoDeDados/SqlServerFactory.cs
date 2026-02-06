using System;

namespace DesignPatterns.Creational.FactoryMethod.BancoDeDados;

public class SqlServerFactory : DbFactory
{
    public override DbConnector CreateConnector(string connectionString)
    {
        return new SqlServerConector(connectionString);
    }
}
